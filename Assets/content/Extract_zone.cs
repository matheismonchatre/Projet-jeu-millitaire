using System.Collections;
using UnityEngine;

public class Extract_zone : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float extractRange = 3f;
    [SerializeField] private Color gizmoIdleColor = Color.blue;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Extraction")]
    [SerializeField] private float extractDuration = 2f;

    private bool _isExtracting;

    public string InteractionPrompt
    {
        get
        {
            bool aLesArchives = GameState.Instance != null && GameState.Instance.ArchivesVolees;
            if (!aLesArchives) return "Récupère d'abord les archives";
            if (_isExtracting) return "Extraction en cours... reste dans la zone";
            return Player_controler.Prompt("S'extraire");
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= extractRange;
    }

    public void Interact(GameObject interactor)
    {
        if (_isExtracting || !CanInteract(interactor)) return;

        if (!GameState.Instance.ArchivesVolees)
        {
            Debug.Log("[Extract_zone] Tu n'as pas encore les archives !");
            return;
        }

        StartCoroutine(ExtractionRoutine(interactor.transform));
    }

    private IEnumerator ExtractionRoutine(Transform player)
    {
        Debug.Log("[Extract_zone] Extraction lancée");
        _isExtracting = true;
        float timer = 0f;

        while (timer < extractDuration)
        {
            if (Player_controler.DistanceHorizontale(player.position, transform.position) > extractRange)
            {
                Debug.Log("[Extract_zone] Extraction annulée : tu as quitté la zone !");
                _isExtracting = false;
                Player_controler.FinProgression();
                yield break;
            }

            timer += Time.deltaTime;
            Player_controler.DefinirProgression(timer / extractDuration);
            yield return null;
        }

        _isExtracting = false;
        Player_controler.FinProgression();
        GameState.Instance.Victoire();
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, extractRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
