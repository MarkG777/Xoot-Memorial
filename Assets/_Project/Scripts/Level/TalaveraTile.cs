using UnityEngine;

// Azulejo de talavera coleccionable: da puntos y avisa cuántos van.
[RequireComponent(typeof(Collider2D))]
public class TalaveraTile : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private HUDController hud;
    [SerializeField] private AudioClip pickClip;
    [SerializeField] private int points = 50;
    [SerializeField] private int allBonus = 200;

    private Vector3 startPosition;
    private bool taken;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Flota un poco para que se note que se puede recoger
        transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * 3f + startPosition.x) * 0.12f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (taken || other.GetComponentInParent<PlayerLives>() == null) return;

        taken = true;
        var all = transform.parent.GetComponentsInChildren<TalaveraTile>(true);
        int collected = 0;
        foreach (TalaveraTile tile in all)
            if (tile.taken) collected++;

        scoreManager.AddScore(points);
        string text = "Azulejo de talavera " + collected + " de " + all.Length + "  +" + points;
        if (collected == all.Length)
        {
            scoreManager.AddScore(allBonus);
            text = "¡Juntaste los " + all.Length + " azulejos!  +" + (points + allBonus);
        }

        if (hud != null) hud.ShowNotice(text, 2.5f);
        if (pickClip != null) AudioSource.PlayClipAtPoint(pickClip, Camera.main.transform.position, 0.6f);
        gameObject.SetActive(false);
    }
}
