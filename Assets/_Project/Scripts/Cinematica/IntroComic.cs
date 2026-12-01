using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Secuencia inicial (RQF-06): muestra las viñetas del storyboard una tras otra, sin control del jugador.
// Cada viñeta entra con un fundido y se acerca un poco mientras dura; Enter, Espacio o Esc saltan la secuencia.
public class IntroComic : MonoBehaviour
{
    [System.Serializable]
    public class Panel
    {
        public Sprite image;
        [Min(0.5f)] public float duration = 3f;
        public float zoomStart = 1f;
        public float zoomEnd = 1.06f;
        public AudioClip sound;
        [Range(0f, 1f)] public float soundVolume = 1f;
        [Tooltip("Página para leer: no avanza sola y se muestra aunque se salte la secuencia")]
        public bool waitForPlayer;
    }

    [SerializeField] private Image panelImage;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Panel[] panels;
    [SerializeField] private float fadeTime = 0.4f;
    [SerializeField] private string nextScene = "Prototipo_Estacion";

    [Header("Musica de fondo (se apaga poco a poco en la ultima vineta)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float musicFadeTime = 2f;

    [Header("Páginas para leer")]
    [SerializeField] private TMP_Text hintLabel;
    [SerializeField] private string readHint = "Enter o clic para continuar";
    [Tooltip("Tiempo antes de aceptar la tecla, para no pasar dos páginas de un golpe")]
    [SerializeField, Min(0f)] private float readDelay = 0.7f;

    private bool skipRequested;
    private bool reading;
    private bool pageDone;
    private string skipHint;

    private void Start()
    {
        if (hintLabel != null) skipHint = hintLabel.text;
        StartCoroutine(PlaySequence());
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool pressed = keyboard != null
            && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame);

        if (reading)
        {
            Mouse mouse = Mouse.current;
            bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame;
            if (pressed || clicked || (keyboard != null && keyboard.eKey.wasPressedThisFrame)) pageDone = true;
        }
        else if (pressed)
        {
            skipRequested = true;
        }
    }

    private IEnumerator PlaySequence()
    {
        foreach (Panel panel in panels)
        {
            // Al saltar se omiten las viñetas animadas, pero no las páginas que dan el contexto
            if (skipRequested && !panel.waitForPlayer)
            {
                continue;
            }

            panelImage.sprite = panel.image;
            panelImage.rectTransform.localScale = Vector3.one * panel.zoomStart;

            if (audioSource != null)
            {
                // Se corta el efecto anterior para que no se encime con el de la nueva vineta
                audioSource.Stop();
                if (panel.sound != null)
                {
                    audioSource.PlayOneShot(panel.sound, panel.soundVolume);
                }
            }

            if (panel.waitForPlayer)
            {
                yield return ReadPage(panel);
                continue;
            }

            bool isLast = panel == panels[panels.Length - 1];
            float musicStartVolume = musicSource != null ? musicSource.volume : 0f;

            float time = 0f;
            while (time < panel.duration && !skipRequested)
            {
                time += Time.deltaTime;

                // Fundido de entrada al inicio y de salida al final de la viñeta
                float fadeIn = Mathf.Clamp01(time / fadeTime);
                float fadeOut = Mathf.Clamp01((panel.duration - time) / fadeTime);
                panelGroup.alpha = Mathf.Min(fadeIn, fadeOut);

                if (isLast && musicSource != null)
                {
                    musicSource.volume = musicStartVolume * Mathf.Clamp01((panel.duration - time) / musicFadeTime);
                }

                float progress = Mathf.Clamp01(time / panel.duration);
                panelImage.rectTransform.localScale = Vector3.one * Mathf.Lerp(panel.zoomStart, panel.zoomEnd, progress);
                yield return null;
            }
        }

        SceneManager.LoadScene(nextScene);
    }

    // Una página quieta que se queda hasta que el jugador decide continuar
    private IEnumerator ReadPage(Panel panel)
    {
        reading = true;
        pageDone = false;
        panelImage.rectTransform.localScale = Vector3.one;
        if (hintLabel != null) hintLabel.text = readHint;

        float time = 0f;
        while (time < readDelay || !pageDone)
        {
            time += Time.deltaTime;
            panelGroup.alpha = Mathf.Clamp01(time / fadeTime);
            if (time < readDelay) pageDone = false;
            yield return null;
        }

        bool isLast = panel == panels[panels.Length - 1];
        float musicStartVolume = musicSource != null ? musicSource.volume : 0f;
        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            panelGroup.alpha = 1f - t / fadeTime;
            if (isLast && musicSource != null) musicSource.volume = musicStartVolume * (1f - t / fadeTime);
            yield return null;
        }

        panelGroup.alpha = 0f;
        reading = false;
        if (hintLabel != null) hintLabel.text = skipHint;
    }
}
