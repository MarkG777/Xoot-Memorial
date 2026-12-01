using UnityEngine;
using UnityEngine.AI;

// Enemigo que patrulla y persigue con AI Navigation (NavMesh). El NavMeshAgent calcula la ruta
// (los que vuelan rodean las plataformas) y este script mueve el dibujo por esa ruta.
// Las estadísticas vienen de un ScriptableObject; el daño lo hace el Hazard del mismo objeto.
[RequireComponent(typeof(NavMeshAgent))]
public class NavChaser : MonoBehaviour
{
    public enum State { Patrol, Chase, Rest, Crouch, Leap }

    // Altura, sobre el piso, de la franja de NavMesh por la que andan los que caminan
    public const float GroundLane = 0.29f;

    [SerializeField] private NavEnemyStats stats;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteFlipbook walkAnimation;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform player;

    [Header("Patrulla (distancias desde donde empieza)")]
    [SerializeField] private Vector2 patrolA = new Vector2(-2f, 0f);
    [SerializeField] private Vector2 patrolB = new Vector2(2f, 0f);
    [Tooltip("Solo caminantes: orillas de su plataforma")]
    [SerializeField] private float minX;
    [SerializeField] private float maxX;

    [Header("Dibujos")]
    [SerializeField] private Sprite stillSprite;
    [SerializeField] private Sprite crouchSprite;
    [SerializeField] private Sprite leapSprite;

    [Header("Aviso cuando empieza a perseguir")]
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip cueClip;

    private NavMeshAgent agent;
    private PlayerLives lives;
    private Vector3 home;
    private bool ready;
    private bool goingToB = true;
    private float timer;
    private float hopTimer;
    private float leapFrom;
    private float leapTo;
    private float facing = 1f;

    public State CurrentState { get; private set; }
    public NavEnemyStats Stats => stats;
    public Vector3 Home => home;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        home = transform.position;
        if (player != null) lives = player.GetComponent<PlayerLives>();
    }

    private void OnEnable()
    {
        if (lives != null) lives.Respawned += ReturnHome;
    }

    private void OnDisable()
    {
        if (lives != null) lives.Respawned -= ReturnHome;
    }

    private void Start()
    {
        // El agente solo puede encenderse sobre el NavMesh: primero se mueve ahí y luego regresa a su lugar
        NavMeshHit hit;
        if (NavMesh.SamplePosition(NavPoint(home), out hit, 1.5f, agent.areaMask))
        {
            transform.position = hit.position;
            agent.enabled = true;
            ready = agent.isOnNavMesh && agent.Warp(hit.position);
            transform.position = home;
        }

        if (!ready) Debug.LogWarning(name + ": no hay NavMesh cerca de " + home);
    }

    // Punto del NavMesh que corresponde a una posición del juego
    private Vector3 NavPoint(Vector3 position)
    {
        float y = stats.Flies ? position.y : home.y + GroundLane;
        return new Vector3(position.x, y, 0f);
    }

    private bool Place(Vector3 position)
    {
        NavMeshHit hit;
        if (!NavMesh.SamplePosition(NavPoint(position), out hit, 1.5f, agent.areaMask)) return false;

        return agent.Warp(hit.position);
    }

    private void GoTo(Vector3 position, float speed)
    {
        NavMeshHit hit;
        agent.speed = speed;
        if (NavMesh.SamplePosition(NavPoint(position), out hit, 2f, agent.areaMask)) agent.SetDestination(hit.position);
    }

    private void Update()
    {
        if (!ready) return;

        bool playing = levelManager == null || levelManager.IsPlaying;
        agent.isStopped = !playing || CurrentState == State.Crouch || CurrentState == State.Leap;
        if (!playing) return;

        timer += Time.deltaTime;
        if (CurrentState == State.Patrol) Patrol();
        else if (CurrentState == State.Chase) Chase();
        else if (CurrentState == State.Rest) Rest();
        else if (CurrentState == State.Crouch) Crouch();

        if (CurrentState == State.Leap) Leap();
        else if (CurrentState != State.Crouch) Follow();
    }

    private void Patrol()
    {
        if (SeesPlayer())
        {
            SetState(State.Chase);
            if (cueSource != null && cueClip != null) cueSource.PlayOneShot(cueClip, 0.5f);
            return;
        }

        Vector2 offset = goingToB ? patrolB : patrolA;
        Vector3 target = home + (Vector3)offset;
        GoTo(target, stats.PatrolSpeed);

        Vector2 current = agent.nextPosition;
        Vector2 wanted = NavPoint(target);
        if (Vector2.Distance(current, wanted) < 0.2f || (!agent.pathPending && agent.hasPath && agent.remainingDistance < 0.15f))
            goingToB = !goingToB;
    }

    private bool SeesPlayer()
    {
        if (player == null) return false;

        Vector2 target = player.position;
        if (stats.Flies)
            return Vector2.Distance(target, transform.position) <= stats.DetectRadius
                && DistanceToRoute(target) <= stats.Leash;

        return Mathf.Abs(target.y - home.y) <= stats.DetectHeight
            && Mathf.Abs(target.x - transform.position.x) <= stats.DetectRadius
            && Mathf.Abs(target.x - home.x) <= stats.Leash + 0.6f;
    }

    // Distancia de un punto a la línea de la patrulla: el territorio del volador
    private float DistanceToRoute(Vector2 point)
    {
        Vector2 a = (Vector2)home + patrolA;
        Vector2 b = (Vector2)home + patrolB;
        Vector2 line = b - a;
        float t = line.sqrMagnitude < 0.01f ? 0f : Mathf.Clamp01(Vector2.Dot(point - a, line) / line.sqrMagnitude);
        return Vector2.Distance(point, a + line * t);
    }

    private void Chase()
    {
        if (!SeesPlayer())
        {
            SetState(State.Patrol);
            return;
        }

        float dx = player.position.x - transform.position.x;
        if (stats.PounceDistance > 0f && Mathf.Abs(dx) <= stats.PounceDistance)
        {
            // Se agazapa mirando a Aketzali: el aviso antes del salto
            facing = dx < 0f ? -1f : 1f;
            SetState(State.Crouch);
            Show(crouchSprite);
            return;
        }

        // Los voladores apuntan al pecho; los caminantes no salen de su territorio
        Vector3 target = player.position + Vector3.up * 0.6f;
        if (!stats.Flies) target.x = ClampToTerritory(player.position.x);
        GoTo(target, stats.ChaseSpeed);
    }

    private float ClampToTerritory(float x)
    {
        return Mathf.Clamp(x, Mathf.Max(minX, home.x - stats.Leash), Mathf.Min(maxX, home.x + stats.Leash));
    }

    private void Rest()
    {
        GoTo(home, stats.PatrolSpeed);
        if (timer >= stats.RestSeconds) SetState(State.Patrol);
    }

    private void Crouch()
    {
        spriteRenderer.transform.localPosition = new Vector3(Mathf.Sin(timer * 40f) * 0.04f, 0f, 0f);
        if (timer < stats.CrouchSeconds) return;

        spriteRenderer.transform.localPosition = Vector3.zero;
        leapFrom = transform.position.x;
        leapTo = ClampToTerritory(leapFrom + facing * stats.PounceLength);
        SetState(State.Leap);
        Show(leapSprite);
    }

    private void Leap()
    {
        float t = Mathf.Clamp01(timer / stats.LeapSeconds);
        float x = Mathf.Lerp(leapFrom, leapTo, t);
        transform.position = new Vector3(x, home.y + Mathf.Sin(t * Mathf.PI) * stats.PounceHeight, 0f);
        if (t < 1f) return;

        // Cae, y el agente continúa desde ahí
        Place(transform.position);
        SetState(State.Rest);
    }

    // El dibujo sigue la ruta del agente
    private void Follow()
    {
        Vector3 next = agent.nextPosition;
        Vector3 before = transform.position;
        float moved = Mathf.Abs(next.x - before.x);

        if (stats.Flies)
        {
            float bob = Mathf.Sin(Time.time * 3f) * 0.06f;
            transform.position = new Vector3(next.x, next.y + bob, 0f);
        }
        else
        {
            bool walking = moved > 0.002f;
            float height = 0f;
            if (stats.HopHeight > 0f && walking)
            {
                hopTimer += Time.deltaTime;
                height = Mathf.Abs(Mathf.Sin(hopTimer / stats.HopSeconds * Mathf.PI)) * stats.HopHeight;
            }

            transform.position = new Vector3(next.x, home.y + height, 0f);
        }

        float step = next.x - before.x;
        if (Mathf.Abs(step) > 0.003f) facing = step < 0f ? -1f : 1f;
        spriteRenderer.flipX = facing < 0f;

        bool moving = stats.Flies || moved > 0.002f;
        if (walkAnimation != null) walkAnimation.enabled = moving;
        if (!moving && stillSprite != null) spriteRenderer.sprite = stillSprite;
    }

    private void Show(Sprite sprite)
    {
        if (walkAnimation != null) walkAnimation.enabled = false;
        if (sprite != null) spriteRenderer.sprite = sprite;
        spriteRenderer.flipX = facing < 0f;
    }

    private void SetState(State next)
    {
        CurrentState = next;
        timer = 0f;
    }

    // Después de atacar se retira: da tiempo de escapar
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!ready || other.GetComponentInParent<PlayerLives>() == null) return;
        if (CurrentState == State.Patrol || CurrentState == State.Chase) SetState(State.Rest);
    }

    // Cuando Aketzali reaparece, el enemigo ya está de vuelta en su casa
    private void ReturnHome()
    {
        if (!ready) return;

        spriteRenderer.transform.localPosition = Vector3.zero;
        Place(home);
        transform.position = home;
        SetState(State.Rest);
    }

    private void OnDrawGizmosSelected()
    {
        if (stats == null) return;

        Gizmos.color = new Color(1f, 0.4f, 0.2f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, stats.DetectRadius);
        Vector3 center = Application.isPlaying ? home : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(center + (Vector3)patrolA, center + (Vector3)patrolB);
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || agent == null || !agent.enabled || !agent.hasPath) return;

        Gizmos.color = Color.red;
        Vector3[] corners = agent.path.corners;
        for (int i = 1; i < corners.Length; i++) Gizmos.DrawLine(corners[i - 1], corners[i]);
    }
}
