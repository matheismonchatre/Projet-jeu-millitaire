using System.Collections;
using UnityEngine;

public class HackScreen : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float hackRange = 2.5f;
    [SerializeField] private Color gizmoIdleColor = Color.cyan;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Piratage")]
    [SerializeField] private float hackDuration = 5f;
    [SerializeField] private float moveTolerance = 0.3f; 

    [Header("Matériau")]
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private Material hackedMaterial;

    [Header("Porte à ouvrir (choisir son nom dans la liste)")]
    [SerializeField, NomPorte] private string nomPorte;

    [Header("Son (3D : plus on est loin, moins on l'entend)")]
    [SerializeField] private AudioClip sonPiratage;
    [SerializeField, Range(0f, 1f)] private float volumeSon = 1f;
    [SerializeField] private float distanceSonMax = 15f;

    private bool _isHacked;
    private bool _isHacking;
    private float _progress;
    private AudioSource _source;

    public string InteractionPrompt
    {
        get
        {
            if (_isHacked) return "";
            if (_isHacking) return "Piratage en cours... reste immobile";
            return Player_controler.Prompt("Pirater l'écran");
        }
    }

    private void Awake()
    {
        _source = AudioManager.CreerSource3D(gameObject, 1f, distanceSonMax, true);
        _source.clip = sonPiratage;
        _source.volume = volumeSon;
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
        Debug.Log("[HackScreen] Piratage lancé sur '" + name + "'");
        _isHacking = true;
        _progress = 0f;
        float timer = 0f;
        Vector3 startPosition = player.position;

        if (sonPiratage != null) _source.Play();

        while (timer < hackDuration)
        {
            bool leftZone = Player_controler.DistanceHorizontale(player.position, transform.position) > hackRange;
            bool moved = Player_controler.DistanceHorizontale(player.position, startPosition) > moveTolerance;

            if (leftZone || moved)
            {
                Debug.Log("[HackScreen] Piratage annulé : tu as bougé !");
                _isHacking = false;
                _progress = 0f;
                _source.Stop();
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
        _source.Stop();
        Player_controler.FinProgression();
        Debug.Log("[HackScreen] Piratage terminé !");

        if (screenRenderer != null && hackedMaterial != null)
        {
            screenRenderer.material = hackedMaterial; 
        }

        Porte.OuvrirParNom(nomPorte);
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, hackRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
