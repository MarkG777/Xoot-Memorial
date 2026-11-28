using UnityEngine;

// Cocodrilo de pantano: solo asoma los ojos, avisa moviendo el agua y salta a morder.
// Mientras está sumergido no hace daño (el agua sí, con su propio Hazard).
public class SwampCroc : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Collider2D biteArea;
    [SerializeField] private Sprite eyesSprite;
    [SerializeField] private Sprite biteSprite;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform player;

    [Header("Salto")]
    [SerializeField] private float jumpHeight = 1.6f;
    [SerializeField] private float waitSeconds = 2.4f;
    [SerializeField] private float warningSeconds = 0.8f;
    [SerializeField] private float jumpSeconds = 1.1f;
    [SerializeField] private float startOffset;

    [Header("Aviso sonoro, solo si Aketzali está cerca")]
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip cueClip;

    private float timer;
    private bool warned;
    private Vector3 home;

    public bool IsDangerous { get; private set; }

    private void Awake()
    {
        home = transform.localPosition; // local: así puede subir junto con el pantano
        timer = startOffset;
        Rest(0f);
    }

    private void Update()
    {
        if (levelManager != null && !levelManager.IsPlaying) return;

        timer += Time.deltaTime;
        float t = Mathf.Repeat(timer, waitSeconds + warningSeconds + jumpSeconds);

        bool warning = t >= waitSeconds && t < waitSeconds + warningSeconds;
        float jumpTime = t - waitSeconds - warningSeconds;
        IsDangerous = jumpTime >= 0f;
        if (warning && !warned) PlayCue();
        warned = warning;

        if (IsDangerous)
        {
            float height = Mathf.Sin(jumpTime / jumpSeconds * Mathf.PI) * jumpHeight;
            body.sprite = biteSprite;
            transform.localPosition = home + Vector3.up * height;
            if (player != null) body.flipX = player.position.x < transform.position.x;
            if (biteArea != null) biteArea.enabled = height > 0.35f;
        }
        else
        {
            // Aviso: los ojos tiemblan antes de saltar
            Rest(warning ? Mathf.Sin(timer * 40f) * 0.07f : 0f);
        }
    }

    private void Rest(float shake)
    {
        body.sprite = eyesSprite;
        transform.localPosition = home + new Vector3(shake, 0f, 0f);
        if (biteArea != null) biteArea.enabled = false;
    }

    private void PlayCue()
    {
        if (cueSource == null || cueClip == null || player == null) return;
        if (Vector2.Distance(player.position, transform.position) > 6.5f) return;

        cueSource.panStereo = Mathf.Clamp((transform.position.x - player.position.x) / 4f, -1f, 1f);
        cueSource.PlayOneShot(cueClip, 0.3f);
    }
}
