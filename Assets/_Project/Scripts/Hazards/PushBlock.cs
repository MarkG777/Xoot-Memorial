using UnityEngine;

// Bloque de piedra que avisa temblando, cruza la plataforma y empuja a Aketzali para tirarla.
// No quita corazones: el peligro es caer. Se puede saltar por encima.
// Solo es sólido mientras empuja: en reposo desaparece, para que nunca tape un salto.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PushBlock : MonoBehaviour
{
    [SerializeField] private float travel = 5f; // positivo: hacia la derecha; negativo: hacia la izquierda
    [SerializeField] private float restSeconds = 2.8f;
    [SerializeField] private float warningSeconds = 0.8f;
    [SerializeField] private float pushSeconds = 1.1f;
    [Tooltip("Pausa después de empujar, antes de volver a empezar")]
    [SerializeField] private float returnSeconds = 1.3f;
    [SerializeField] private float startOffset;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform visual;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private SpriteRenderer look;
    private Vector2 home;
    private float timer;
    private bool pushing;
    private Rigidbody2D pushed;
    private int pushedStep = -10;
    private int step;

    public bool IsPushing => pushing;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        if (visual != null) look = visual.GetComponent<SpriteRenderer>();
        body.bodyType = RigidbodyType2D.Kinematic;
        home = body.position;
        timer = startOffset;
        Show(false, false);
    }

    private void FixedUpdate()
    {
        step++;
        if (levelManager != null && !levelManager.IsPlaying) return;

        timer += Time.fixedDeltaTime;
        float t = Mathf.Repeat(timer, restSeconds + warningSeconds + pushSeconds + returnSeconds);
        bool warning = t >= restSeconds && t < restSeconds + warningSeconds;
        float moving = t - restSeconds - warningSeconds;
        bool nowPushing = moving >= 0f && moving < pushSeconds;

        // Aviso: aparece medio transparente y temblando, todavía sin estorbar
        float shake = warning ? Mathf.Sin(timer * 45f) * 0.07f : 0f;
        if (visual != null) visual.localPosition = new Vector3(shake, visual.localPosition.y, 0f);
        Show(warning, nowPushing);

        if (!nowPushing)
        {
            // Escondido, regresa a su orilla
            if (pushing || body.position != home) body.position = home;
            pushing = false;
            pushed = null;
            return;
        }

        pushing = true;
        Vector2 next = home + Vector2.right * (travel * (moving / pushSeconds));
        Vector2 delta = next - body.position;
        body.MovePosition(next);

        // Mientras avanza, arrastra a quien tenga enfrente
        bool forward = delta.x * travel > 0f;
        if (forward && pushed != null && step - pushedStep <= 2 && pushed.simulated) pushed.position += new Vector2(delta.x, 0f);
    }

    private void Show(bool warning, bool solid)
    {
        box.enabled = solid;
        if (look == null) return;

        look.enabled = warning || solid;
        Color color = look.color;
        color.a = solid ? 1f : 0.55f;
        look.color = color;
    }

    private void OnCollisionEnter2D(Collision2D collision) => Remember(collision);

    private void OnCollisionStay2D(Collision2D collision) => Remember(collision);

    private void Remember(Collision2D collision)
    {
        if (collision.collider.GetComponentInParent<PlayerLives>() == null) return;

        // Solo empuja si está por delante y no parada encima del bloque
        float ahead = (collision.collider.bounds.center.x - body.position.x) * travel;
        if (ahead <= 0f || collision.collider.bounds.min.y > body.position.y + 0.35f) return;

        pushed = collision.rigidbody;
        pushedStep = step;
    }
}
