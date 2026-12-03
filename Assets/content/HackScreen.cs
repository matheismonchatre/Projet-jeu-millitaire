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
    [SerializeField] private float moveTolerance = 0.3f; // si le joueur bouge plus que ça, le piratage est annulé

    [Header("Matériau")]
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private Material hackedMaterial;

    [Header("Porte à ouvrir (choisir son nom dans la liste)")]
    [SerializeField, NomPorte] private string nomPorte;

    private bool _isHacked;
    private bool _isHacking;
    private float _progress;

    public string InteractionPrompt
    {
        get
        {
            if (_isHacked) return "Écran piraté";
            if (_isHacking) return "Piratage en cours... " + Mathf.RoundToInt(_progress * 100f) + "%";
            return "[E] Pirater l'écran";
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
        Debug.Log("[HackScreen] Piratage lancé sur '" + name + "'");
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
                Debug.Log("[HackScreen] Piratage annulé : tu as bougé !");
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
        Debug.Log("[HackScreen] Piratage terminé !");

        if (screenRenderer != null && hackedMaterial != null)
        {
            screenRenderer.material = hackedMaterial; // montre la réussite
        }

        Porte.OuvrirParNom(nomPorte);
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, hackRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
