using UnityEngine;

// Plataforma que va y viene. Si Aketzali está encima, la lleva consigo.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Cuánto se aleja de su punto inicial hacia cada lado")]
    [SerializeField] private Vector2 distance = new Vector2(1.4f, 0f);
    [Tooltip("Segundos que tarda en ir y volver")]
    [SerializeField] private float period = 5f;
    [Range(0f, 1f)]
    [SerializeField] private float startPhase;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private Vector2 center;
    private float time;
    private Rigidbody2D rider;
    private int riderStep = -10;
    private int step;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        center = body.position;
        time = startPhase * period;
    }

    private void FixedUpdate()
    {
        step++;
        time += Time.fixedDeltaTime;
        Vector2 next = center + distance * Mathf.Sin(time / period * Mathf.PI * 2f);
        Vector2 delta = next - body.position;

        // Solo lleva a quien tocó su parte de arriba en el último paso de física
        if (rider != null && step - riderStep <= 2 && rider.simulated) rider.position += delta;

        body.MovePosition(next);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Remember(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Remember(collision);
    }

    private void Remember(Collision2D collision)
    {
        if (collision.collider.GetComponentInParent<PlayerLives>() == null) return;
        if (collision.collider.bounds.min.y < box.bounds.max.y - 0.15f) return;

        rider = collision.rigidbody;
        riderStep = step;
    }
}
