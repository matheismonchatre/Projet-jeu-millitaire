using UnityEngine;
using UnityEngine.AI;

public enum RoleGarde { Sentinelle, Tireur }


[RequireComponent(typeof(NavMeshAgent), typeof(GuardPatrol))]
public class GuardRoles : MonoBehaviour
{
    [Header("Rôle")]
    [SerializeField] private RoleGarde _role = RoleGarde.Sentinelle;

    [Header("Cône de vision")]
    [SerializeField, Range(10f, 180f)] private float _angleVision = 60f;
    [SerializeField] private float _distanceVision = 8f;
    [SerializeField] private float _hauteurYeux = 1f;
    [Tooltip("Layers qui NE bloquent PAS la vue (ex : les autres gardes). Tout le reste (murs, portes...) bloque.")]
    [SerializeField] private LayerMask _couchesIgnorees; 

    [Header("Détection par % du corps visible")]
    [Tooltip("Part du corps du joueur qui doit être visible pour être repéré. 0.15 = 15 % (donc caché à 95 % = pas vu).")]
    [SerializeField, Range(0f, 1f)] private float _corpsVisibleMinimum = 0.15f;
    [SerializeField] private bool _montrerPointsCorps = true; 

    [Header("Sentinelle")]
    [SerializeField] private float _agrandissementCone = 1.5f;     
    [SerializeField] private float _multiplicateurVitesse = 1.2f; 
    [SerializeField] private float _acceleration = 2f;            
    [SerializeField] private float _rayonCapture = 1.5f;         

    [Header("Tireur")]
    [SerializeField] private float _agrandissementAngleTireur = 1.25f; 
    [SerializeField] private int _ballesParRafale = 5;            
    [SerializeField] private float _delaiEntreBalles = 0.15f;     
    [SerializeField] private float _delaiEntreRafales = 2f;       
    [SerializeField, Range(0.1f, 1f)] private float _multiplicateurVitesseTireur = 0.5f; 
    [SerializeField] private float _distanceArretTir = 4f;        
    [SerializeField] private Balle _prefabBalle;
    [SerializeField] private Transform _pointTir;                 

    [Header("Cachette")]
    [SerializeField] private bool _sentinelleCaptureLaCachette = true; 
    [SerializeField] private float _rayonDecouverteCachette = 2.2f; 
    [SerializeField] private float _dureeMemoireCachette = 15f;   

    [Header("Sons (3D)")]
    [SerializeField] private AudioClip _sonRepere;   
    [SerializeField] private AudioClip _sonTir;      
    [SerializeField, Range(0f, 1f)] private float _volumeSons = 1f;
    [SerializeField] private float _distanceSonMax = 25f;
    [SerializeField] private float _intervalleSonRepere = 4f;    
    [SerializeField] private float _distanceAlerteSonore = 15f;  

    [Header("Rotation en action")]
    [SerializeField] private float _vitesseRotation = 8f;

    [Header("Gizmos")]
    [SerializeField] private Color _couleurCone = Color.yellow;
    [SerializeField] private Color _couleurConeAction = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color _couleurCaptureInactive = Color.gray;

    [Header("Debug")]
    [SerializeField] private bool _afficherLogs = true;

    private const int NbPoints = 15;
    private static readonly float[] s_hauteurs = { 0.1f, 0.3f, 0.5f, 0.7f, 0.9f };
    private static readonly float[] s_cotes = { -0.8f, 0f, 0.8f };
    private readonly Vector3[] _pointsDebug = new Vector3[NbPoints];
    private readonly bool[] _pointsVisibles = new bool[NbPoints];
    private readonly RaycastHit[] _impacts = new RaycastHit[16];
    private bool _debugValide;

    private NavMeshAgent _agent;
    private GuardPatrol _patrol;
    private Collider _colliderJoueur;

    private bool _enAction;
    private bool _zoneCaptureActive;
    private bool _sait;           
    private float _timerMemoire;
    private float _timerTir;
    private float _timerSonRepere;
    private int _ballesTirees;
    private GuardStateMachine _machine;
    private Vector3 _dernierePosition;

    private int _frameVision = -1; 
    private bool _resultatVision;

    public float MultiplicateurAlerte { get; set; } = 1f;

    public float CorpsVisible { get; private set; }

    public Vector3 DernierePosition => _dernierePosition;

    public bool EnPoursuite => _enAction;
    public void DefinirDernierePosition(Vector3 position) { _dernierePosition = position; }

    private Transform Joueur => Player_controler.Instance != null ? Player_controler.Instance.transform : null;

    // ---------- Cône actuel ----------

    private float AngleActuel
    {
        get
        {
            float m = MultiplicateurAlerte;
            if (_enAction) m *= (_role == RoleGarde.Sentinelle) ? _agrandissementCone : _agrandissementAngleTireur;
            return Mathf.Min(_angleVision * m, 360f);
        }
    }

    private float DistanceActuelle
    {
        get
        {
            float m = MultiplicateurAlerte;
            if (_enAction && _role == RoleGarde.Sentinelle) m *= _agrandissementCone;
            return _distanceVision * m;
        }
    }

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _patrol = GetComponent<GuardPatrol>();
        _machine = GetComponent<GuardStateMachine>();
        PreparerModeleBalle();
    }

    private void Update()
    {
        if (!GameState.PartieEnCours) return;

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

        Vector3 vers = joueur.position - transform.position;
        vers.y = 0f;
        if (vers.magnitude > DistanceActuelle) return false;

        Vector3 avant = transform.forward;
        avant.y = 0f;
        if (Vector3.Angle(avant, vers) > AngleActuel * 0.5f) return false;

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
        Vector3 droite = Vector3.Cross(Vector3.up, vers.normalized);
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

   
    private bool PointVisible(Vector3 origine, Vector3 point, Transform joueur)
    {
        Vector3 direction = point - origine;
        float distance = direction.magnitude;
        if (distance < 0.01f) return true;

        int masque = ~_couchesIgnorees.value;
        int nb = Physics.RaycastNonAlloc(origine, direction / distance, _impacts, distance, masque, QueryTriggerInteraction.Ignore);

        float plusProche = float.MaxValue;
        bool visible = true;

        for (int k = 0; k < nb; k++)
        {
            Transform objet = _impacts[k].transform;
            if (objet.IsChildOf(transform)) continue; 

            if (_impacts[k].distance < plusProche)
            {
                plusProche = _impacts[k].distance;
                visible = objet.IsChildOf(joueur);    
            }
        }

        return visible;
    }

  
    public bool ConnaitPosition()
    {
        return _sait || VoitJoueur();
    }

    // Appel par PlayerHide 
    public void MemoriserCachette()
    {
        _sait = true;
        _timerMemoire = _dureeMemoireCachette;
    }

    // ---------- Action (appelée par la state machine) ----------

    public void EntrerAction()
    {
        _enAction = true;
        _agent.isStopped = false;
        _patrol.DefinirRotationExterne(true);
        _timerTir = 0.3f; 
        _ballesTirees = 0;
        EmettreSonRepere();
        _timerSonRepere = _intervalleSonRepere;

        Transform joueur = Joueur;
        if (joueur != null) _dernierePosition = joueur.position;
    }

    public void SortirAction()
    {
        _enAction = false;
        _zoneCaptureActive = false;
        _agent.isStopped = false;
        _patrol.DefinirRotationExterne(false);
    }

    public void UpdateAction()
    {
        Transform joueur = Joueur;
        if (joueur == null) return;

        bool voit = VoitJoueur();
        if (voit || _sait) _dernierePosition = joueur.position;

        _timerSonRepere -= Time.deltaTime;
        if (_timerSonRepere <= 0f)
        {
            EmettreSonRepere();
            _timerSonRepere = _intervalleSonRepere;
        }

        if (_role == RoleGarde.Sentinelle) ActionSentinelle(voit, joueur);
        else ActionTireur(voit, joueur);
    }

    private void ActionSentinelle(bool voit, Transform joueur)
    {
        float vitesseCible = _patrol.VitesseDeBase * _patrol.MultiplicateurVitesse * _multiplicateurVitesse;
        _agent.speed = Mathf.MoveTowards(_agent.speed, vitesseCible, _acceleration * Time.deltaTime);

        _agent.isStopped = false;
        _agent.SetDestination(_dernierePosition);
        TournerVers(voit ? joueur.position : _agent.steeringTarget);

        
        _zoneCaptureActive = voit;
        if (voit && Player_controler.DistanceHorizontale(transform.position, joueur.position) <= _rayonCapture)
        {
            GameState.Instance.GameOver("Tu as été capturé par une sentinelle !");
        }
    }

    private void ActionTireur(bool voit, Transform joueur)
    {
        float vitessePatrouille = _patrol.VitesseDeBase * _patrol.MultiplicateurVitesse;

        if (voit)
        {
            
            _agent.speed = vitessePatrouille * _multiplicateurVitesseTireur;

            float distance = Player_controler.DistanceHorizontale(transform.position, joueur.position);
            if (distance > _distanceArretTir)
            {
                _agent.isStopped = false;
                _agent.SetDestination(joueur.position);
            }
            else
            {
                _agent.isStopped = true; 
            }

            TournerVers(joueur.position);

            _timerTir -= Time.deltaTime;
            if (_timerTir <= 0f)
            {
                Tirer(joueur);
                _ballesTirees++;

                if (_ballesTirees >= _ballesParRafale)
                {
                    _ballesTirees = 0;
                    _timerTir = _delaiEntreRafales;
                }
                else
                {
                    _timerTir = _delaiEntreBalles;
                }
            }
        }
        else
        {
            _agent.speed = vitessePatrouille;
            _agent.isStopped = false;
            _agent.SetDestination(_dernierePosition);
            TournerVers(_agent.steeringTarget);
        }
    }

    private void Tirer(Transform joueur)
    {
        if (_prefabBalle == null)
        {
            Debug.LogError("[Garde " + name + "] 'Prefab Balle' est vide : il ne peut pas tirer !");
            return;
        }

        Vector3 origine = _pointTir != null
            ? _pointTir.position
            : transform.position + Vector3.up * _hauteurYeux + transform.forward * 0.5f;

        Vector3 direction = joueur.position - origine;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;

        Balle balle = Instantiate(_prefabBalle, origine, Quaternion.LookRotation(direction));
        balle.gameObject.SetActive(true);
        if (_afficherLogs) Debug.Log("[Garde " + name + "] tire (balle " + (_ballesTirees + 1) + "/" + _ballesParRafale + ")");
        AudioManager.JouerSon3D(_sonTir, origine, _volumeSons, _distanceSonMax);
    }

    private void PreparerModeleBalle()
    {
        if (_role != RoleGarde.Tireur || _prefabBalle == null) return;

        if (_prefabBalle.gameObject.scene.IsValid())
        {
            Debug.LogWarning("[Garde " + name + "] 'Prefab Balle' est un objet de la scène : utilise plutôt le PREFAB du dossier Project.");
            _prefabBalle.gameObject.SetActive(false);
        }
    }

    private void EmettreSonRepere()
    {
        AudioManager.JouerSon3D(_sonRepere, transform.position, _volumeSons, _distanceSonMax);

        
        if (_machine != null) GuardStateMachine.EmettreBruit(transform.position, _distanceAlerteSonore, _machine);
    }

    private void TournerVers(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion cible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, cible, _vitesseRotation * Time.deltaTime);
    }

    
    private void VerifierCaptureCachette()
    {
        Transform joueur = Joueur;
        if (!_sait || joueur == null || !PlayerHide.JoueurEstCache) return;

        if (Player_controler.DistanceHorizontale(transform.position, joueur.position) <= _rayonDecouverteCachette)
        {
            Debug.Log("[Garde " + name + "] a découvert le joueur caché : il le fait sortir !");
            PlayerHide.ForcerSortie();
            _dernierePosition = joueur.position;

            if (_role == RoleGarde.Sentinelle && _sentinelleCaptureLaCachette)
            {
                GameState.Instance.GameOver("Une sentinelle t'a trouvé dans ta cachette !");
            }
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

    private void OnDrawGizmosSelected()
    {
        Player_controler.DrawCircleXZ(transform.position, _distanceAlerteSonore, new Color(1f, 0.5f, 1f, 0.6f), 40);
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

            if (i == 0 || i == segments) Gizmos.DrawLine(origine, point); 
            if (i > 0) Gizmos.DrawLine(precedent, point);                  
            precedent = point;
        }
    }
}