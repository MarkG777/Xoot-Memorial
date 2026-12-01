using UnityEngine;

// Estadísticas de un enemigo que navega con NavMesh. Se cambian aquí sin tocar escenas ni código.
[CreateAssetMenu(fileName = "Enemigo", menuName = "Xoot/Estadísticas de enemigo")]
public class NavEnemyStats : ScriptableObject
{
    [SerializeField] private string displayName = "Enemigo";
    [Tooltip("Vuela libre rodeando plataformas; si no, camina sobre su plataforma")]
    [SerializeField] private bool flies;

    [Header("Movimiento")]
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private float chaseSpeed = 1.8f;

    [Header("Percepción")]
    [SerializeField] private float detectRadius = 3.5f;
    [Tooltip("Solo caminantes: diferencia de altura en la que todavía ven a Aketzali")]
    [SerializeField] private float detectHeight = 1.2f;
    [Tooltip("Qué tanto se aleja de su casa al perseguir")]
    [SerializeField] private float leash = 3.2f;
    [Tooltip("Después de atacar, tiempo en que se retira y no persigue")]
    [SerializeField] private float restSeconds = 2.5f;

    [Header("Brincos al moverse (0 = no brinca)")]
    [SerializeField] private float hopHeight;
    [SerializeField] private float hopSeconds = 0.6f;

    [Header("Salto de caza (0 = no salta)")]
    [SerializeField] private float pounceDistance;
    [SerializeField] private float pounceLength = 3f;
    [SerializeField] private float pounceHeight = 0.75f;
    [SerializeField] private float crouchSeconds = 0.8f;
    [SerializeField] private float leapSeconds = 0.65f;

    public string DisplayName => displayName;
    public bool Flies => flies;
    public float PatrolSpeed => patrolSpeed;
    public float ChaseSpeed => chaseSpeed;
    public float DetectRadius => detectRadius;
    public float DetectHeight => detectHeight;
    public float Leash => leash;
    public float RestSeconds => restSeconds;
    public float HopHeight => hopHeight;
    public float HopSeconds => hopSeconds;
    public float PounceDistance => pounceDistance;
    public float PounceLength => pounceLength;
    public float PounceHeight => pounceHeight;
    public float CrouchSeconds => crouchSeconds;
    public float LeapSeconds => leapSeconds;
}
