using UnityEngine;

// Enciende un lanzador (nubes o rocas) solo mientras Aketzali está en cierta altura del nivel.
public class HeightActivator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private BatSpawner clouds;
    [SerializeField] private TearSpawner rocks;
    [SerializeField] private float minHeight;
    [SerializeField] private float maxHeight = 5f;

    private bool inside;

    private void Update()
    {
        if (player == null) return;

        bool now = player.position.y >= minHeight && player.position.y <= maxHeight;
        if (now == inside) return;

        inside = now;
        if (clouds != null)
        {
            if (now) clouds.Prime();
            clouds.Active = now;
        }

        if (rocks != null)
        {
            if (now) rocks.Prime();
            rocks.Active = now;
        }
    }
}
