using UnityEngine;

// El pantano sube cuando Aketzali ya va alto: desde ahí, cualquier caída termina en el agua
// donde están los cocodrilos.
public class RisingSwamp : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private HUDController hud;
    [Tooltip("Altura de Aketzali a partir de la cual sube el agua (ya pasó el punto seguro de arriba)")]
    [SerializeField] private float triggerHeight = 9.6f;
    [SerializeField] private float riseDistance = 6f;
    [SerializeField] private float riseSpeed = 2f;
    [SerializeField] private string notice = "El pantano está subiendo... ¡no te caigas!";

    [Tooltip("Altura mínima del último punto seguro: así nunca se reaparece bajo el agua")]
    [SerializeField] private float minSafeHeight = 5f;

    [Tooltip("Cuánto debe haber subido el agua para que aparezcan sus cocodrilos (ya dentro del mapa)")]
    [SerializeField] private float crocsAppearAt = 4.5f;

    private PlayerLives lives;
    private Renderer[] waterRenderers;
    private SwampCroc[] crocs;
    private Vector3 start;
    private bool rising;
    private bool crocsOut;
    private float risen;

    private void Awake()
    {
        start = transform.position;
        if (player != null) lives = player.GetComponent<PlayerLives>();

        // Antes de subir, nada de este pantano se ve: está debajo del mapa
        crocs = GetComponentsInChildren<SwampCroc>(true);
        foreach (var croc in crocs) croc.gameObject.SetActive(false);

        var visible = new System.Collections.Generic.List<Renderer>();
        foreach (var item in GetComponentsInChildren<Renderer>(true))
            if (item.GetComponentInParent<SwampCroc>(true) == null) visible.Add(item);
        waterRenderers = visible.ToArray();
        ShowWater(false);
    }

    private void ShowWater(bool show)
    {
        foreach (var item in waterRenderers) item.enabled = show;
    }

    private void Update()
    {
        if (player == null || (levelManager != null && !levelManager.IsPlaying)) return;

        if (!rising && player.position.y >= triggerHeight && (lives == null || lives.CheckpointPosition.y >= minSafeHeight))
        {
            rising = true;
            ShowWater(true);
            if (hud != null) hud.ShowNotice(notice, 3f);
        }

        if (!rising || risen >= riseDistance) return;

        risen = Mathf.Min(riseDistance, risen + riseSpeed * Time.deltaTime);
        transform.position = start + Vector3.up * risen;

        if (!crocsOut && risen >= Mathf.Min(crocsAppearAt, riseDistance))
        {
            crocsOut = true;
            foreach (var croc in crocs) croc.gameObject.SetActive(true);
        }
    }
}
