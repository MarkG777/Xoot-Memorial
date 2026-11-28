using UnityEngine;

// Bloque de piedra que avisa temblando, cruza la plataforma y empuja a Aketzali para tirarla.
// No quita corazones: el peligro es caer. Se puede saltar por encima.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PushBlock : MonoBehaviour
{
    [SerializeField] private float travel = 5f; // positivo: hacia la derecha; negativo: hacia la izquierda
    [SerializeField] private float restSeconds = 2.8f;
    [SerializeField] private float warningSeconds = 0.8f;
    [SerializeField] private float pushSeconds = 1.1f;
    [SerializeField] private float returnSeconds = 1.3f;
    [SerializeField] private float startOffset;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform visual;

    private Rigidbody2D body;
    private Vector2 home;
    private float timer;
    private Rigidbody2D pushed;
    private int pushedStep = -10;
    private int step;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        home = body.position;
        timer = startOffset;
    }

    private void FixedUpdate()
    {
        step++;
        if (levelManager != null && !levelManager.IsPlaying) return;

        timer += Time.fixedDeltaTime;
        float t = Mathf.Repeat(timer, restSeconds + warningSeconds + pushSeconds + returnSeconds);
        float amount = 0f;
        float shake = 0f;

        if (t >= restSeconds && t < restSeconds + warningSeconds) shake = Mathf.Sin(timer * 45f) * 0.07f;
        else if (t >= restSeconds + warningSeconds)
        {
            float moving = t - restSeconds - warningSeconds;
            amount = moving < pushSeconds ? moving / pushSeconds : 1f - (moving - pushSeconds) / returnSeconds;
        }

        if (visual != null) visual.localPosition = new Vector3(shake, visual.localPosition.y, 0f);

        Vector2 next = home + Vector2.right * (travel * amount);
        Vector2 delta = next - body.position;
        body.MovePosition(next);

        // Mientras avanza, arrastra a quien tenga enfrente
        bool forward = delta.x * travel > 0f;
        if (forward && pushed != null && step - pushedStep <= 2 && pushed.simulated) pushed.position += new Vector2(delta.x, 0f);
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
