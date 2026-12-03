using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// À mettre sur le Joueur. Trouve tout seul les objets interactifs de la scène (aucun Collider ni Layer nécessaire).
/// Chaque objet interactif décide lui-même si le joueur est assez près (CanInteract).
/// </summary>
public class Player_controler : MonoBehaviour
{
    // Tout le monde (gardes, balles, UI...) retrouve le joueur ici : rien à assigner dans l'Inspector
    public static Player_controler Instance { get; private set; }

    [SerializeField, SaisieTouche] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private bool afficherLogs = true;

    private readonly List<MonoBehaviour> _interactables = new List<MonoBehaviour>();
    private MonoBehaviour _cible;
    private float _timerListe;

    // Texte à afficher à l'écran (lu par UiStage)
    public string PromptActuel => _cible != null ? ((IInteractable)_cible).InteractionPrompt : "";

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        RafraichirListe();
    }

    private void Update()
    {
        // Pas d'interaction en pause, dans le menu ou sur un écran de fin
        if (GameState.Instance != null && !GameState.Instance.EnCours)
        {
            _cible = null;
            return;
        }

        // On rescanne la scène 1 fois par seconde
        _timerListe -= Time.deltaTime;
        if (_timerListe <= 0f)
        {
            RafraichirListe();
            _timerListe = 1f;
        }

        TrouverLaPlusProche();

        if (Input.GetKeyDown(interactKey))
        {
            if (_cible != null)
            {
                Log("Touche " + interactKey + " pressée -> Interact() sur '" + _cible.name + "'");
                ((IInteractable)_cible).Interact(gameObject);
            }
            else
            {
                Log("Touche " + interactKey + " pressée mais aucun objet interactif à portée.");
            }
        }
    }

    private void RafraichirListe()
    {
        _interactables.Clear();
        foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (mb is IInteractable) _interactables.Add(mb);
        }
        Log(_interactables.Count + " objet(s) interactif(s) trouvé(s) dans la scène.");
    }

    private void TrouverLaPlusProche()
    {
        MonoBehaviour meilleur = null;
        float meilleureDistance = float.MaxValue;

        foreach (MonoBehaviour mb in _interactables)
        {
            if (mb == null || !mb.isActiveAndEnabled) continue;

            IInteractable interactable = (IInteractable)mb;
            if (!interactable.CanInteract(gameObject)) continue; // trop loin, déjà fait, etc.

            float distance = DistanceHorizontale(transform.position, mb.transform.position);
            if (distance < meilleureDistance)
            {
                meilleureDistance = distance;
                meilleur = mb;
            }
        }

        if (meilleur != _cible)
        {
            _cible = meilleur;
            Log(_cible != null
                ? "Cible : '" + _cible.name + "' -> " + ((IInteractable)_cible).InteractionPrompt
                : "Plus de cible à portée.");
        }
    }

    private void Log(string message)
    {
        if (afficherLogs) Debug.Log("[Interaction] " + message);
    }

    // ---------- Outils partagés par tous les scripts de zone ----------

    public static float DistanceHorizontale(Vector3 a, Vector3 b)
    {
        return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }

    // Dessine une zone : couleur "inside" si le joueur est dedans, sinon "idle"
    public static void DrawZoneJoueur(Vector3 center, float radius, Color idle, Color inside)
    {
        bool dedans = false;
        Player_controler joueur = Instance != null ? Instance : FindFirstObjectByType<Player_controler>();
        if (joueur != null)
        {
            dedans = DistanceHorizontale(center, joueur.transform.position) <= radius;
        }
        DrawCircleXZ(center, radius, dedans ? inside : idle, 40);
    }

    public static void DrawCircleXZ(Vector3 center, float radius, Color color, int segments = 36)
    {
        Gizmos.color = color;
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(Mathf.Cos(0f) * radius, 0f, Mathf.Sin(0f) * radius);

        for (int i = 1; i <= segments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * angleStep);
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(rad) * radius, 0f, Mathf.Sin(rad) * radius);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
}
