using UnityEngine;

// Fumarola del volcán: descansa, avisa con humo pequeño y lanza un chorro que quita un corazón.
public class SteamVent : MonoBehaviour
{
    [SerializeField] private SpriteRenderer jet;
    [SerializeField] private Collider2D damageArea;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform player;

    [Header("Ritmo (segundos)")]
    [SerializeField] private float restSeconds = 2.4f;
    [SerializeField] private float warningSeconds = 0.9f;
    [SerializeField] private float eruptSeconds = 1.1f;
    [SerializeField] private float startOffset;

    [Header("Aviso sonoro, solo si Aketzali está cerca")]
    [SerializeField] private AudioSource cueSource;
    [SerializeField] private AudioClip cueClip;

    [SerializeField] private Sprite[] jetFrames;

    private float timer;
    private bool warned;

    // Para saber si es seguro pasar
    public bool IsDangerous { get; private set; }
    public float SecondsUntilWarning { get; private set; }

    private void Awake()
    {
        timer = startOffset;
        Show(0f, false);
    }

    private void Update()
    {
        if (levelManager != null && !levelManager.IsPlaying) return;

        timer += Time.deltaTime;
        float cycle = restSeconds + warningSeconds + eruptSeconds;
        float t = Mathf.Repeat(timer, cycle);

        bool warning = t >= restSeconds && t < restSeconds + warningSeconds;
        bool erupting = t >= restSeconds + warningSeconds;
        IsDangerous = erupting;
        SecondsUntilWarning = warning || erupting ? 0f : restSeconds - t;

        if (warning && !warned) PlayCue();
        warned = warning;

        if (erupting) Show(1f, true);
        else if (warning) Show(0.18f + 0.07f * Mathf.Sin(timer * 30f), false);
        else Show(0f, false);
    }

    private void Show(float height, bool hurts)
    {
        if (damageArea != null) damageArea.enabled = hurts;
        if (jet == null) return;

        jet.enabled = height > 0f;
        jet.transform.localScale = new Vector3(hurts ? 1f : 0.55f, height, 1f);
        if (jetFrames != null && jetFrames.Length > 0)
            jet.sprite = jetFrames[(int)(timer * 10f) % jetFrames.Length];
    }

    private void PlayCue()
    {
        if (cueSource == null || cueClip == null || player == null) return;
        if (Vector2.Distance(player.position, transform.position) > 7f) return;

        cueSource.panStereo = Mathf.Clamp((transform.position.x - player.position.x) / 4f, -1f, 1f);
        cueSource.PlayOneShot(cueClip, 0.25f);
    }
}
