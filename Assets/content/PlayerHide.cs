using UnityEngine;

public enum TypeCachette { Armoire, Buisson }

public class PlayerHide : MonoBehaviour, IInteractable
{
    public static bool JoueurEstCache { get; private set; }
    private static PlayerHide s_active;

    [Header("Type de cachette")]
    [SerializeField] private TypeCachette _type = TypeCachette.Armoire;
    [SerializeField] private Transform _pointCachette;

    [Header("Buisson : sortie en se déplaçant")]
    [SerializeField] private float _delaiAvantSortieMouvement = 0.4f; 

    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float _hideRange = 2f;
    [SerializeField] private Color gizmoIdleColor = Color.gray;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    private GameObject _occupant;
    private Vector3 _positionAvant;
    private float _tempsCache;
    private ControleurTopDown _controle;
    private Rigidbody _rb;
    private Collider[] _colliders;
    private Renderer[] _rendus;

    public string InteractionPrompt
    {
        get
        {
            if (_occupant != null) return Player_controler.Prompt("Sortir");
            return Player_controler.Prompt(_type == TypeCachette.Armoire ? "Se cacher dans l'armoire" : "Se cacher dans le buisson");
        }
    }

    private void Awake()
    {
        JoueurEstCache = false;
        s_active = null;
    }

    private void Update()
    {
        if (_occupant == null || _type != TypeCachette.Buisson) return;
        if (GameState.Instance != null && !GameState.Instance.EnCours) return;
        if (Time.time - _tempsCache < _delaiAvantSortieMouvement) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
        {
            Sortir();
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_occupant != null) return interactor == _occupant; 
        if (JoueurEstCache) return false;                       
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= _hideRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        if (_occupant == null) Cacher(interactor);
        else Sortir();
    }

    public static void ForcerSortie()
    {
        if (s_active != null) s_active.Sortir();
    }

    private void Cacher(GameObject joueur)
    {
        _occupant = joueur;
        _controle = joueur.GetComponent<ControleurTopDown>();
        _rb = joueur.GetComponent<Rigidbody>();
        _colliders = joueur.GetComponentsInChildren<Collider>();
        _rendus = joueur.GetComponentsInChildren<Renderer>();

        foreach (GuardRoles garde in FindObjectsByType<GuardRoles>(FindObjectsSortMode.None))
        {
            if (garde.EnPoursuite || garde.VoitJoueur())
            {
                garde.MemoriserCachette();
                Debug.Log("[PlayerHide] Le garde '" + garde.name + "' sait que le joueur se cache ici.");
            }
        }

        _positionAvant = joueur.transform.position;

        if (_controle != null) _controle.enabled = false;
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.isKinematic = true;
        }
        foreach (Collider c in _colliders) c.enabled = false;
        foreach (Renderer r in _rendus) r.enabled = false;

        Vector3 centre = (_pointCachette != null ? _pointCachette : transform).position;
        centre.y = joueur.transform.position.y;
        joueur.transform.position = centre;

        JoueurEstCache = true;
        s_active = this;
        _tempsCache = Time.time;
        Debug.Log("[PlayerHide] Le joueur se cache dans '" + name + "'");
    }

    private void Sortir()
    {
        if (_occupant == null) return;

        _occupant.transform.position = _positionAvant;

        foreach (Collider c in _colliders) c.enabled = true;
        foreach (Renderer r in _rendus) r.enabled = true;
        if (_rb != null) _rb.isKinematic = false;
        if (_controle != null) _controle.enabled = true;

        JoueurEstCache = false;
        s_active = null;
        _occupant = null;
        Debug.Log("[PlayerHide] Le joueur sort de '" + name + "'");
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, _hideRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}