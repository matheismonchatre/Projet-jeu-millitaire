using System.Collections;
using UnityEngine;

public class HackGenerator : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float hackRange = 2.5f;
    [SerializeField] private Color gizmoIdleColor = Color.yellow;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Piratage")]
    [SerializeField] private float hackDuration = 6f;
    [SerializeField] private float moveTolerance = 0.3f;

    [Header("Matériau")]
    [SerializeField] private Renderer generatorRenderer;
    [SerializeField] private Material hackedMaterial;

    [Header("Lasers à désactiver")]
    [SerializeField] private GameObject[] lasers;

    [Header("Sons (3D : il faut être assez proche pour les entendre)")]
    [SerializeField] private AudioClip sonGenerateur;            
    [SerializeField] private float distanceSonGenerateur = 12f;  
    [SerializeField] private AudioClip sonPiratage;
    [SerializeField] private float distanceSonPiratage = 15f;
    [SerializeField, Range(0f, 1f)] private float volumeSon = 1f;

    private bool _isHacked;
    private bool _isHacking;
    private float _progress;
    private AudioSource _sourceGenerateur;
    private AudioSource _sourcePiratage;

    public string InteractionPrompt
    {
        get
        {
            if (_isHacked) return "";
            if (_isHacking) return "Piratage du générateur... reste immobile";
            return Player_controler.Prompt("Pirater le générateur");
        }
    }

    private void Awake()
    {
        _sourceGenerateur = AudioManager.CreerSource3D(gameObject, 1f, distanceSonGenerateur, true);
        _sourceGenerateur.clip = sonGenerateur;
        _sourceGenerateur.volume = volumeSon;

        _sourcePiratage = AudioManager.CreerSource3D(gameObject, 1f, distanceSonPiratage, true);
        _sourcePiratage.clip = sonPiratage;
        _sourcePiratage.volume = volumeSon;
    }

    private void Start()
    {
        if (sonGenerateur != null) _sourceGenerateur.Play();
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_isHacked) return false;
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= hackRange;
    }

    public void Interact(GameObject interactor)
    {
        if (_isHacking || !CanInteract(interactor)) return;

        StartCoroutine(HackRoutine(interactor.transform));
    }

    private IEnumerator HackRoutine(Transform player)
    {
        Debug.Log("[HackGenerator] Piratage lancé sur '" + name + "'");
        _isHacking = true;
        _progress = 0f;
        float timer = 0f;
        Vector3 startPosition = player.position;

        if (sonPiratage != null) _sourcePiratage.Play();

        while (timer < hackDuration)
        {
            bool leftZone = Player_controler.DistanceHorizontale(player.position, transform.position) > hackRange;
            bool moved = Player_controler.DistanceHorizontale(player.position, startPosition) > moveTolerance;

            if (leftZone || moved)
            {
                Debug.Log("[HackGenerator] Piratage annulé : tu as bougé !");
                _isHacking = false;
                _progress = 0f;
                _sourcePiratage.Stop();
                Player_controler.FinProgression();
                yield break;
            }

            timer += Time.deltaTime;
            _progress = timer / hackDuration;
            Player_controler.DefinirProgression(_progress);
            yield return null;
        }

        _isHacking = false;
        _isHacked = true;
        Player_controler.FinProgression();
        _sourcePiratage.Stop();
        _sourceGenerateur.Stop(); 
        Debug.Log("[HackGenerator] Piratage terminé : lasers désactivés, générateur coupé.");

        if (generatorRenderer != null && hackedMaterial != null)
        {
            generatorRenderer.material = hackedMaterial;
        }

        foreach (GameObject laser in lasers)
        {
            if (laser != null) laser.SetActive(false);
        }
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, hackRange, gizmoIdleColor, gizmoPlayerInsideColor);

        Player_controler.DrawCircleXZ(transform.position, distanceSonGenerateur, new Color(0.4f, 0.7f, 1f, 0.5f), 40);
    }
}
