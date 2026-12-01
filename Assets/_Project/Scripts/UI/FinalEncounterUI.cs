using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Encuentro final con el Ente del Olvido: no se pelea, se le devuelve su historia
// ordenando los cinco lugares del viaje. El final depende de los recuerdos restaurados.
public class FinalEncounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueLabel;
    [SerializeField] private GameObject placesGroup;
    [Tooltip("En el orden correcto del viaje")]
    [SerializeField] private Button[] placeButtons;
    [SerializeField] private string[] levelScenes;
    [SerializeField] private CanvasGroup entity;
    [SerializeField] private string endScene = "Cierre";

    [Header("Solo en el final verdadero: el álbum a color y la carta del amigo")]
    [SerializeField] private GameObject epilogue;
    [SerializeField] private Image epiloguePicture;
    [SerializeField] private Button epilogueButton;
    [SerializeField] private Sprite[] epiloguePages;

    private static readonly string[] Pages =
    {
        "Entre la niebla hay una figura sin rostro. Es el Ente del Olvido.\n\nHa borrado nombres, fechas y fotografías por todo el camino.",
        "No quiere pelear. Ya no recuerda quién fue, por eso se lleva los recuerdos de los demás.\n\nTú traes algo que él perdió: una historia contada completa."
    };

    private int page;
    private int step;
    private bool solved;
    private bool trueEnding;
    private int epilogueIndex;

    private void Start()
    {
        for (int i = 0; i < placeButtons.Length; i++)
        {
            int index = i;
            placeButtons[i].onClick.AddListener(() => Choose(index));
        }

        continueButton.onClick.AddListener(Next);
        if (epilogueButton != null) epilogueButton.onClick.AddListener(Next);
        if (epilogue != null) epilogue.SetActive(false);
        placesGroup.SetActive(false);
        ShowPage();
    }

    private void ShowPage()
    {
        titleText.text = "El encuentro";
        bodyText.text = Pages[page];
        feedbackText.text = "";
        continueLabel.text = "Continuar";
    }

    private void Next()
    {
        if (solved)
        {
            if (trueEnding && epilogue != null && epiloguePages != null && epilogueIndex < epiloguePages.Length)
            {
                epilogue.SetActive(true);
                epiloguePicture.sprite = epiloguePages[epilogueIndex++];
                return;
            }

            SceneManager.LoadScene(endScene);
            return;
        }

        page++;
        if (page < Pages.Length)
        {
            ShowPage();
            return;
        }

        titleText.text = "Devuélvele su historia";
        bodyText.text = "Cuéntale tu viaje: toca los lugares en el orden en que recuperaste cada recuerdo.";
        continueButton.gameObject.SetActive(false);
        placesGroup.SetActive(true);
    }

    private void Choose(int index)
    {
        if (index != step)
        {
            // Equivocarse no penaliza: solo se empieza a contar de nuevo
            feedbackText.text = "La niebla se confunde. Empieza a contarlo otra vez.";
            step = 0;
            foreach (Button button in placeButtons) button.interactable = true;
            return;
        }

        placeButtons[index].interactable = false;
        step++;
        if (entity != null) entity.alpha = Mathf.Lerp(1f, 0.2f, (float)step / placeButtons.Length);
        feedbackText.text = step + " de " + placeButtons.Length;
        if (step == placeButtons.Length) ShowEnding();
    }

    private void ShowEnding()
    {
        solved = true;
        placesGroup.SetActive(false);
        continueButton.gameObject.SetActive(true);
        continueLabel.text = "Terminar";
        feedbackText.text = "";

        int restored = 0;
        foreach (string scene in levelScenes)
            if (LevelSaves.IsCompleted(scene)) restored++;

        trueEnding = restored >= levelScenes.Length;
        if (trueEnding)
        {
            titleText.text = "Final verdadero";
            bodyText.text = "Al escuchar la historia completa, la niebla se abre. El Ente recuerda y suelta lo que se había llevado.\n\nEn la fotografía el rostro de tu amigo vuelve a verse con claridad.\n\n«Ya te recuerdo.»";
        }
        else
        {
            titleText.text = "Final incompleto";
            bodyText.text = "La niebla se detiene, pero no se va. Faltan recuerdos: restauraste " + restored + " de " + levelScenes.Length +
                ".\n\nEn la fotografía el rostro de tu amigo sigue borroso. Recorre los lugares que faltan y vuelve.";
        }
    }
}
