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

    private PlayerLives lives;
    private Vector3 start;
    private bool rising;
    private float risen;

    private void Awake()
    {
        start = transform.position;
        if (player != null) lives = player.GetComponent<PlayerLives>();
    }

    private void Update()
    {
        if (player == null || (levelManager != null && !levelManager.IsPlaying)) return;

        if (!rising && player.position.y >= triggerHeight && (lives == null || lives.CheckpointPosition.y >= minSafeHeight))
        {
            rising = true;
            if (hud != null) hud.ShowNotice(notice, 3f);
        }

        if (!rising || risen >= riseDistance) return;

        risen = Mathf.Min(riseDistance, risen + riseSpeed * Time.deltaTime);
        transform.position = start + Vector3.up * risen;
    }
}
