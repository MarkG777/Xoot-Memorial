using UnityEngine;

// Cazador que acecha (el puma de Puebla): patrulla, al ver a Aketzali se agazapa como aviso
// y salta hacia donde está. Nunca sale de su recorrido. El daño lo hace el Hazard del objeto.
public class Pouncer : MonoBehaviour
{
    private enum State { Walk, Crouch, Leap, Rest }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteFlipbook walkAnimation;
    [SerializeField] private Sprite crouchSprite;
    [SerializeField] private Sprite leapSprite;
    [SerializeField] private Sprite restSprite;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform player;

    [Header("Recorrido (distancias desde donde empieza)")]
    [SerializeField] private float leftDistance = 2f;
    [SerializeField] private float rightDistance = 2f;
    [SerializeField] private float walkSpeed = 1.2f;

    [Header("Salto de caza")]
    [SerializeField] private float noticeDistance = 4f;
    [SerializeField] private float heightRange = 1.2f;
    [SerializeField] private float crouchSeconds = 0.8f;
    [SerializeField] private float leapSeconds = 0.65f;
    [SerializeField] private float leapDistance = 3f;
    [SerializeField] private float leapHeight = 0.75f;
    [Tooltip("Tiempo que descansa después de saltar: el momento de pasar")]
    [SerializeField] private float restSeconds = 1.8f;

    [Header("Gruñido de aviso")]
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip cueClip;

    private State state = State.Walk;
    private float startX;
    private float startY;
    private float timer;
    private float direction = -1f;
    private float leapFrom;
    private float leapTo;

    private void Awake()
    {
        startX = transform.position.x;
        startY = transform.position.y;
        spriteRenderer.flipX = direction < 0f;
    }

    private void Update()
    {
        if (levelManager != null && !levelManager.IsPlaying) return;

        timer += Time.deltaTime;
        if (state == State.Walk) Walk();
        else if (state == State.Crouch) Crouch();
        else if (state == State.Leap) Leap();
        else if (timer >= restSeconds) StartWalking();
    }

    private void Walk()
    {
        float limit = direction > 0f ? startX + rightDistance : startX - leftDistance;
        Vector3 position = transform.position;
        position.x = Mathf.MoveTowards(position.x, limit, walkSpeed * Time.deltaTime);
        transform.position = position;
        if (Mathf.Approximately(position.x, limit)) direction = -direction;
        spriteRenderer.flipX = direction < 0f;

        if (!SeesPlayer()) return;

        // Se agazapa mirando a Aketzali y gruñe
        Face(player.position.x - transform.position.x);
        SetState(State.Crouch, crouchSprite);
        if (cueSource != null && cueClip != null) cueSource.PlayOneShot(cueClip, 0.6f);
    }

    private bool SeesPlayer()
    {
        if (player == null) return false;

        return Mathf.Abs(player.position.x - transform.position.x) <= noticeDistance
            && Mathf.Abs(player.position.y - startY) <= heightRange;
    }

    private void Crouch()
    {
        // Tiembla un poco antes de saltar
        spriteRenderer.transform.localPosition = new Vector3(Mathf.Sin(timer * 40f) * 0.04f, 0f, 0f);
        if (timer < crouchSeconds) return;

        spriteRenderer.transform.localPosition = Vector3.zero;
        leapFrom = transform.position.x;
        leapTo = Mathf.Clamp(leapFrom + direction * leapDistance, startX - leftDistance, startX + rightDistance);
        SetState(State.Leap, leapSprite);
    }

    private void Leap()
    {
        float t = Mathf.Clamp01(timer / leapSeconds);
        Vector3 position = transform.position;
        position.x = Mathf.Lerp(leapFrom, leapTo, t);
        position.y = startY + Mathf.Sin(t * Mathf.PI) * leapHeight;
        transform.position = position;

        if (t >= 1f) SetState(State.Rest, restSprite);
    }

    private void StartWalking()
    {
        // Si quedó en una orilla, camina hacia el otro lado
        if (transform.position.x <= startX - leftDistance + 0.05f) direction = 1f;
        else if (transform.position.x >= startX + rightDistance - 0.05f) direction = -1f;

        state = State.Walk;
        timer = 0f;
        if (walkAnimation != null) walkAnimation.enabled = true;
    }

    private void SetState(State next, Sprite sprite)
    {
        state = next;
        timer = 0f;
        if (walkAnimation != null) walkAnimation.enabled = false;
        spriteRenderer.sprite = sprite;
    }

    private void Face(float side)
    {
        direction = side < 0f ? -1f : 1f;
        spriteRenderer.flipX = direction < 0f;
    }

    // Muestra el recorrido en la vista de escena
    private void OnDrawGizmosSelected()
    {
        float center = Application.isPlaying ? startX : transform.position.x;
        var from = new Vector3(center - leftDistance, transform.position.y + 0.1f, 0f);
        var to = new Vector3(center + rightDistance, transform.position.y + 0.1f, 0f);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(from, 0.12f);
        Gizmos.DrawWireSphere(to, 0.12f);
    }
}
