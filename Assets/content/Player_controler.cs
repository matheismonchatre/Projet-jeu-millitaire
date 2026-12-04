using System.Collections.Generic;
using UnityEngine;


public class Player_controler : MonoBehaviour
{
    public static Player_controler Instance { get; private set; }

    [SerializeField, SaisieTouche] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private bool afficherLogs = true;

    private readonly List<MonoBehaviour> _interactables = new List<MonoBehaviour>();
    private MonoBehaviour _cible;
    private float _timerListe;

  
    public string PromptActuel => _cible != null ? ((IInteractable)_cible).InteractionPrompt : "";

    public static string NomTouche => Instance != null ? Instance.interactKey.ToString() : "E";

    public static float ProgressionAction { get; private set; } = -1f;
    public static void DefinirProgression(float valeur) { ProgressionAction = Mathf.Clamp01(valeur); }
    public static void FinProgression() { ProgressionAction = -1f; }

    public static string Prompt(string action)
    {
        return "[" + NomTouche + "] " + action;
    }

    private void Awake()
    {
        Instance = this;
        ProgressionAction = -1f;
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
        if (GameState.Instance != null && !GameState.Instance.EnCours)
        {
            _cible = null;
            return;
        }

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
            if (!interactable.CanInteract(gameObject)) continue; 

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


    public static float DistanceHorizontale(Vector3 a, Vector3 b)
    {
        return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }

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
