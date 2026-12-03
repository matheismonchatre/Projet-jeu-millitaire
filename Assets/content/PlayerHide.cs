using UnityEngine;

public enum TypeCachette { Armoire, Buisson }

/// <summary>
/// À mettre sur l'armoire (cube) ou le buisson. E = se cacher, E = ressortir.
/// Les gardes qui voient le joueur se cacher viennent le chercher quand même.
/// </summary>
public class PlayerHide : MonoBehaviour, IInteractable
{
    // Les gardes lisent cette valeur pour savoir si le joueur est caché
    public static bool JoueurEstCache { get; private set; }

    [Header("Type de cachette")]
    [SerializeField] private TypeCachette _type = TypeCachette.Armoire;
    [SerializeField] private Transform _pointCachette; // vide = le centre de l'objet

    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float _hideRange = 2f;
    [SerializeField] private Color gizmoIdleColor = Color.gray;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    private GameObject _occupant;
    private Vector3 _positionAvant;
    private ControleurTopDown _controle;
    private Rigidbody _rb;
    private Collider[] _colliders;
    private Renderer[] _rendus;

    public string InteractionPrompt
    {
        get
        {
            if (_occupant != null) return "[E] Sortir";
            return _type == TypeCachette.Armoire ? "[E] Se cacher dans l'armoire" : "[E] Se cacher dans le buisson";
        }
    }

    private void Awake()
    {
        JoueurEstCache = false;
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_occupant != null) return interactor == _occupant; // seul celui qui est dedans peut sortir
        if (JoueurEstCache) return false;                       // déjà caché ailleurs
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= _hideRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        if (_occupant == null) Cacher(interactor);
        else Sortir();
    }

    private void Cacher(GameObject joueur)
    {
        _occupant = joueur;
        _controle = joueur.GetComponent<ControleurTopDown>();
        _rb = joueur.GetComponent<Rigidbody>();
        _colliders = joueur.GetComponentsInChildren<Collider>();
        _rendus = joueur.GetComponentsInChildren<Renderer>();

        // 1) Les gardes qui voient le joueur MAINTENANT retiendront sa cachette
        foreach (GuardRoles garde in FindObjectsByType<GuardRoles>(FindObjectsSortMode.None))
        {
            if (garde.VoitJoueur()) garde.MemoriserCachette();
        }

        // 2) On cache et on bloque le joueur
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
    }

    private void Sortir()
    {
        _occupant.transform.position = _positionAvant;

        foreach (Collider c in _colliders) c.enabled = true;
        foreach (Renderer r in _rendus) r.enabled = true;
        if (_rb != null) _rb.isKinematic = false;
        if (_controle != null) _controle.enabled = true;

        JoueurEstCache = false;
        _occupant = null;
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, _hideRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
