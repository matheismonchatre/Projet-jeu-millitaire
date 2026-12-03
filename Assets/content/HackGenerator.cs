using System.Collections;
using UnityEngine;

/// <summary>Même principe que HackScreen, mais à la fin les lasers disparaissent.</summary>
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

    private bool _isHacked;
    private bool _isHacking;
    private float _progress;

    public string InteractionPrompt
    {
        get
        {
            if (_isHacked) return "Générateur piraté";
            if (_isHacking) return "Piratage du générateur... " + Mathf.RoundToInt(_progress * 100f) + "%";
            return "[E] Pirater le générateur";
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_isHacked || _isHacking) return false;
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= hackRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        StartCoroutine(HackRoutine(interactor.transform));
    }

    private IEnumerator HackRoutine(Transform player)
    {
        Debug.Log("[HackGenerator] Piratage lancé sur '" + name + "'");
        _isHacking = true;
        _progress = 0f;
        float timer = 0f;
        Vector3 startPosition = player.position;

        while (timer < hackDuration)
        {
            bool leftZone = Player_controler.DistanceHorizontale(player.position, transform.position) > hackRange;
            bool moved = Player_controler.DistanceHorizontale(player.position, startPosition) > moveTolerance;

            if (leftZone || moved)
            {
                Debug.Log("[HackGenerator] Piratage annulé : tu as bougé !");
                _isHacking = false;
                _progress = 0f;
                yield break;
            }

            timer += Time.deltaTime;
            _progress = timer / hackDuration;
            yield return null;
        }

        _isHacking = false;
        _isHacked = true;
        Debug.Log("[HackGenerator] Piratage terminé : lasers désactivés.");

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
    }
}
