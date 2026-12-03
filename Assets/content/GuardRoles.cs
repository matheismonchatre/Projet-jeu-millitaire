using UnityEngine;
using UnityEngine.AI;

public enum RoleGarde { Sentinelle, Tireur }

/// <summary>
/// Cône de vision + comportement du rôle (Sentinelle ou Tireur).
/// Le garde retrouve le joueur tout seul (Player_controler.Instance) : rien à assigner.
/// C'est GuardStateMachine qui décide QUAND le garde passe en "action".
/// </summary>
[RequireComponent(typeof(NavMeshAgent), typeof(GuardPatrol))]
public class GuardRoles : MonoBehaviour
{
    [Header("Rôle")]
    [SerializeField] private RoleGarde _role = RoleGarde.Sentinelle;

    [Header("Cône de vision")]
    [SerializeField, Range(10f, 180f)] private float _angleVision = 60f;
    [SerializeField] private float _distanceVision = 8f;
    [SerializeField] private float _hauteurYeux = 1f;
    [SerializeField] private LayerMask _obstacles = ~0; // idéalement : seulement la layer des murs

    [Header("Détection par % du corps visible")]
    [Tooltip("Part du corps du joueur qui doit être visible pour être repéré. 0.15 = 15 % (donc caché à 95 % = pas vu).")]
    [SerializeField, Range(0f, 1f)] private float _corpsVisibleMinimum = 0.15f;
    [SerializeField] private bool _montrerPointsCorps = true; // lignes vertes/rouges en Gizmo

    [Header("Sentinelle")]
    [SerializeField] private float _multiplicateurCone = 2f;      // le cône double
    [SerializeField] private float _multiplicateurVitesse = 1.2f; // +20 %
    [SerializeField] private float _acceleration = 2f;            // vitesse gagnée par seconde
    [SerializeField] private float _rayonCapture = 1.5f;          // zone de capture (cercle)

    [Header("Tireur")]
    [SerializeField] private float _multiplicateurAngle = 1.5f;   // champ de vision plus large
    [SerializeField] private float _cadenceTir = 1f;              // secondes entre deux balles
    [SerializeField] private Balle _prefabBalle;
    [SerializeField] private Transform _pointTir;                 // vide = devant le garde

    [Header("Cachette")]
    [SerializeField] private float _rayonCaptureCachette = 1.2f;
    [SerializeField] private float _tempsMemoire = 8f;            // durée pendant laquelle il se souvient

    [Header("Rotation en action")]
    [SerializeField] private float _vitesseRotation = 8f;

    [Header("Gizmos")]
    [SerializeField] private Color _couleurCone = Color.yellow;
    [SerializeField] private Color _couleurConeAction = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color _couleurCaptureInactive = Color.gray;

    // Points testés sur le corps : 5 hauteurs x 3 côtés = 15 points (chaque point = 6,7 % du corps)
    private const int NbPoints = 15;
    private static readonly float[] s_hauteurs = { 0.1f, 0.3f, 0.5f, 0.7f, 0.9f };
    private static readonly float[] s_cotes = { -0.8f, 0f, 0.8f };
    private readonly Vector3[] _pointsDebug = new Vector3[NbPoints];
    private readonly bool[] _pointsVisibles = new bool[NbPoints];
    private bool _debugValide;

    private NavMeshAgent _agent;
    private GuardPatrol _patrol;
    private Collider _colliderJoueur;

    private bool _enAction;
    private bool _zoneCaptureActive;
    private bool _sait;            // sait où est le joueur caché
    private float _timerMemoire;
    private float _timerTir;
    private Vector3 _dernierePosition;

    private int _frameVision = -1; // la vision n'est calculée qu'une fois par image
    private bool _resultatVision;

    // La state machine change ce multiplicateur en mode alerte (cône plus grand)
    public float MultiplicateurAlerte { get; set; } = 1f;

    // Part du corps visible à la dernière vérification (0 à 1)
    public float CorpsVisible { get; private set; }

    private Transform Joueur => Player_controler.Instance != null ? Player_controler.Instance.transform : null;

    // ---------- Cône actuel ----------

    private float AngleActuel
    {
        get
        {
            float m = MultiplicateurAlerte;
            if (_enAction) m *= (_role == RoleGarde.Sentinelle) ? _multiplicateurCone : _multiplicateurAngle;
            return Mathf.Min(_angleVision * m, 360f);
        }
    }

    private float DistanceActuelle
    {
        get
        {
            float m = MultiplicateurAlerte;
            if (_enAction && _role == RoleGarde.Sentinelle) m *= _multiplicateurCone;
            return _distanceVision * m;
        }
    }

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _patrol = GetComponent<GuardPatrol>();
    }

    private void Update()
    {
        // Le garde oublie la cachette au bout d'un moment
        if (_sait)
        {
            _timerMemoire -= Time.deltaTime;
            if (_timerMemoire <= 0f) _sait = false;
        }

        VerifierCaptureCachette();
    }

    // ---------- Vision ----------

    public bool VoitJoueur()
    {
        Transform joueur = Joueur;
        if (joueur == null || PlayerHide.JoueurEstCache) return false;

        if (Time.frameCount == _frameVision) return _resultatVision;

        _frameVision = Time.frameCount;
        _resultatVision = CalculerVision(joueur);
        return _resultatVision;
    }

    private bool CalculerVision(Transform joueur)
    {
        _debugValide = false;
        CorpsVisible = 0f;

        // 1) Distance et angle (cône)
        Vector3 vers = joueur.position - transform.position;
        vers.y = 0f;
        if (vers.magnitude > DistanceActuelle) return false;

        Vector3 avant = transform.forward;
        avant.y = 0f;
        if (Vector3.Angle(avant, vers) > AngleActuel * 0.5f) return false;

        // 2) Quelle part du corps est visible (pas cachée par un mur) ?
        CorpsVisible = CalculerCorpsVisible(joueur, vers);
        return CorpsVisible > 0f && CorpsVisible >= _corpsVisibleMinimum;
    }

    private float CalculerCorpsVisible(Transform joueur, Vector3 vers)
    {
        if (_colliderJoueur == null) _colliderJoueur = joueur.GetComponentInChildren<Collider>();

        Bounds b = _colliderJoueur != null
            ? _colliderJoueur.bounds
            : new Bounds(joueur.position + Vector3.up * 0.9f, new Vector3(0.6f, 1.8f, 0.6f));

        float rayon = Mathf.Min(b.extents.x, b.extents.z);
        Vector3 droite = Vector3.Cross(Vector3.up, vers.normalized); // côté du joueur vu depuis le garde
        Vector3 origine = transform.position + Vector3.up * _hauteurYeux;

        int visibles = 0;
        int i = 0;

        foreach (float h in s_hauteurs)
        {
            foreach (float c in s_cotes)
            {
                Vector3 point = new Vector3(b.center.x, b.min.y + b.size.y * h, b.center.z) + droite * (rayon * c);
                bool visible = PointVisible(origine, point, joueur);

                _pointsDebug[i] = point;
                _pointsVisibles[i] = visible;
                if (visible) visibles++;
                i++;
            }
        }

        _debugValide = true;
        return visibles / (float)NbPoints;
    }

    // Un point est visible si aucun mur ne se trouve entre l'oeil du garde et lui
    private bool PointVisible(Vector3 origine, Vector3 point, Transform joueur)
    {
        if (Physics.Linecast(origine, point, out RaycastHit hit, _obstacles, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.IsChildOf(joueur) || hit.transform.IsChildOf(transform);
        }
        return true;
    }

    // Le garde voit OU sait où est le joueur (caché)
    public bool ConnaitPosition()
    {
        return _sait || VoitJoueur();
    }

    // Appelé par PlayerHide quand le garde nous a vus nous cacher
    public void MemoriserCachette()
    {
        _sait = true;
        _timerMemoire = _tempsMemoire;
    }

    // ---------- Action (appelée par la state machine) ----------

    public void EntrerAction()
    {
        _enAction = true;
        _agent.isStopped = false;
        _timerTir = 0.3f; // petit temps de réaction avant le premier tir

        Transform joueur = Joueur;
        if (joueur != null) _dernierePosition = joueur.position;
    }

    public void SortirAction()
    {
        _enAction = false;
        _zoneCaptureActive = false;
        _agent.isStopped = false;
    }

    public void UpdateAction()
    {
        Transform joueur = Joueur;
        if (joueur == null) return;

        bool voit = VoitJoueur();
        if (voit || _sait) _dernierePosition = joueur.position;

        if (_role == RoleGarde.Sentinelle) ActionSentinelle(voit, joueur);
        else ActionTireur(voit, joueur);
    }

    private void ActionSentinelle(bool voit, Transform joueur)
    {
        // Accélération progressive jusqu'à +20 %
        float vitesseCible = _patrol.VitesseDeBase * _patrol.MultiplicateurVitesse * _multiplicateurVitesse;
        _agent.speed = Mathf.MoveTowards(_agent.speed, vitesseCible, _acceleration * Time.deltaTime);

        _agent.isStopped = false;
        _agent.SetDestination(_dernierePosition);
        TournerVers(voit ? joueur.position : _agent.steeringTarget);

        // La zone de capture n'est active que si le garde VOIT le joueur
        _zoneCaptureActive = voit;
        if (voit && Player_controler.DistanceHorizontale(transform.position, joueur.position) <= _rayonCapture)
        {
            GameState.Instance.GameOver("Tu as été capturé par une sentinelle !");
        }
    }

    private void ActionTireur(bool voit, Transform joueur)
    {
        if (voit)
        {
            // Il s'arrête, se tourne vers le joueur et tire
            _agent.isStopped = true;
            TournerVers(joueur.position);

            _timerTir -= Time.deltaTime;
            if (_timerTir <= 0f)
            {
                Tirer(joueur);
                _timerTir = _cadenceTir;
            }
        }
        else
        {
            // Il ne voit plus le joueur : il va vers sa dernière position connue
            _agent.isStopped = false;
            _agent.SetDestination(_dernierePosition);
            TournerVers(_agent.steeringTarget);
        }
    }

    private void Tirer(Transform joueur)
    {
        if (_prefabBalle == null) return;

        Vector3 origine = _pointTir != null
            ? _pointTir.position
            : transform.position + Vector3.up * _hauteurYeux + transform.forward * 0.5f;

        Vector3 direction = joueur.position - origine;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;

        Instantiate(_prefabBalle, origine, Quaternion.LookRotation(direction));
    }

    private void TournerVers(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion cible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, cible, _vitesseRotation * Time.deltaTime);
    }

    // Le garde a vu le joueur se cacher : s'il arrive à côté, c'est perdu
    private void VerifierCaptureCachette()
    {
        Transform joueur = Joueur;
        if (!_sait || joueur == null || !PlayerHide.JoueurEstCache) return;

        if (Player_controler.DistanceHorizontale(transform.position, joueur.position) <= _rayonCaptureCachette)
        {
            GameState.Instance.GameOver("Un garde t'a trouvé dans ta cachette !");
        }
    }

    // ---------- Gizmos ----------

    private void OnDrawGizmos()
    {
        DessinerCone(AngleActuel, DistanceActuelle);

        if (_role == RoleGarde.Sentinelle)
        {
            Color couleur = _zoneCaptureActive ? Color.red : _couleurCaptureInactive;
            Player_controler.DrawCircleXZ(transform.position, _rayonCapture, couleur, 24);
        }

        // Lignes vers le corps du joueur : vert = point visible, rouge = point caché derrière un mur
        if (_montrerPointsCorps && Application.isPlaying && _debugValide)
        {
            Vector3 origine = transform.position + Vector3.up * _hauteurYeux;
            for (int i = 0; i < NbPoints; i++)
            {
                Gizmos.color = _pointsVisibles[i] ? Color.green : Color.red;
                Gizmos.DrawLine(origine, _pointsDebug[i]);
            }
        }
    }

    private void DessinerCone(float angle, float distance)
    {
        Gizmos.color = _enAction ? _couleurConeAction : _couleurCone;

        Vector3 origine = transform.position;
        int segments = 20;
        Vector3 precedent = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float a = -angle * 0.5f + angle * i / segments;
            Vector3 point = origine + Quaternion.Euler(0f, a, 0f) * transform.forward * distance;

            if (i == 0 || i == segments) Gizmos.DrawLine(origine, point); // les deux côtés du cône
            if (i > 0) Gizmos.DrawLine(precedent, point);                  // l'arc
            precedent = point;
        }
    }
}
