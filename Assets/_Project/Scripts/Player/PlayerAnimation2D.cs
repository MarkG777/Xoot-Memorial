using UnityEngine;

// DE: manda al Animator la velocidad y la dirección (Blend Trees), si está en el suelo y la velocidad vertical.
public class PlayerAnimation2D : MonoBehaviour
{
    [SerializeField] private PlayerController2D controller;
    [SerializeField] private PlayerLives lives;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float damping = 0.08f;

    [Header("DE: la dirección la maneja el Blend Tree")]
    [Tooltip("Apagado: se usa la forma anterior, volteando el sprite")]
    [SerializeField] private bool directionInBlendTree = true;

    [Header("DE: polvo al saltar y al caer")]
    [SerializeField] private ParticleSystem dustEffect;

    private bool wasGrounded = true;
    private float airTime;
    private float facing = 1f; // 1 derecha, -1 izquierda

    private static readonly int SpeedId = Animator.StringToHash("Speed");
    private static readonly int GroundedId = Animator.StringToHash("Grounded");
    private static readonly int VerticalId = Animator.StringToHash("VerticalSpeed");
    private static readonly int HurtId = Animator.StringToHash("Hurt");
    private static readonly int DirectionId = Animator.StringToHash("Direction");

    private void OnEnable()
    {
        controller.Jumped += PlayDust;
    }

    private void OnDisable()
    {
        controller.Jumped -= PlayDust;
    }

    private void PlayDust()
    {
        if (dustEffect != null) dustEffect.Play();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        // Polvo al aterrizar, solo si estuvo un momento en el aire
        if (controller.IsGrounded)
        {
            if (!wasGrounded && airTime > 0.2f) PlayDust();
            airTime = 0f;
        }
        else
        {
            airTime += Time.deltaTime;
        }

        wasGrounded = controller.IsGrounded;

        bool hurt = lives != null && lives.IsHurting;
        Vector2 velocity = controller.Velocity;

        // 0 = reposo, 0.5 = caminar, 1 = correr
        float speed = 0f;
        if (Mathf.Abs(controller.MoveInput) > 0.1f) speed = controller.IsRunning ? 1f : 0.5f;

        animator.SetFloat(SpeedId, speed, damping, Time.deltaTime);
        animator.SetBool(GroundedId, controller.IsGrounded);
        animator.SetFloat(VerticalId, velocity.y);
        animator.SetBool(HurtId, hurt);

        // Se recuerda hacia dónde miraba para que, al detenerse, el reposo conserve ese lado
        if (controller.MoveInput > 0.1f) facing = 1f;
        else if (controller.MoveInput < -0.1f) facing = -1f;

        if (directionInBlendTree)
        {
            animator.SetFloat(DirectionId, facing);
            spriteRenderer.flipX = false; // los clips de la izquierda ya miran hacia ese lado
        }
        else
        {
            spriteRenderer.flipX = facing < 0f;
        }
    }
}
