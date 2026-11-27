using UnityEngine;

// Fondo con foto real: va detrás de todo, cubre el ancho de la pantalla (también en ventanas anchas)
// y baja un poco mientras Aketzali sube, para dar profundidad.
[RequireComponent(typeof(SpriteRenderer))]
public class PhotoBackdrop : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [Tooltip("Ancho mínimo de la foto en unidades del juego")]
    [SerializeField] private float minWidth = 23f;
    [Tooltip("Dónde queda el borde de abajo de la foto, medido desde el borde de abajo de la pantalla")]
    [SerializeField] private float bottomOffset = -1.8f;
    [SerializeField] private float drift = 0.04f;
    [SerializeField] private float maxDrift = 1.4f;

    private SpriteRenderer photo;
    private float startCameraY;

    private void Start()
    {
        photo = GetComponent<SpriteRenderer>();
        if (targetCamera == null) targetCamera = GetComponentInParent<Camera>();
        startCameraY = targetCamera.transform.position.y;
    }

    private void LateUpdate()
    {
        Place(targetCamera.transform.position.y - startCameraY);
    }

    // Pública para poder acomodar la foto también desde el editor
    public void Place(float climbed)
    {
        if (photo == null) photo = GetComponent<SpriteRenderer>();
        if (targetCamera == null) targetCamera = GetComponentInParent<Camera>();
        if (targetCamera == null || photo.sprite == null) return;

        float half = targetCamera.orthographicSize;
        float viewWidth = half * 2f * targetCamera.aspect;
        Vector2 size = photo.sprite.bounds.size;

        float scale = Mathf.Max(minWidth, viewWidth * 1.08f) / size.x;
        transform.localScale = new Vector3(scale, scale, 1f);

        float down = Mathf.Clamp(climbed * drift, 0f, maxDrift);
        float y = -half + bottomOffset + size.y * scale / 2f - down;
        transform.localPosition = new Vector3(0f, y, transform.localPosition.z);
    }
}
