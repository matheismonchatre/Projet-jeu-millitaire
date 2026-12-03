using UnityEngine;

/// <summary>Zone d'extraction : avec les archives volées, appuyer sur E = victoire.</summary>
public class Extract_zone : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float extractRange = 3f;
    [SerializeField] private Color gizmoIdleColor = Color.blue;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    public string InteractionPrompt
    {
        get
        {
            bool aLesArchives = GameState.Instance != null && GameState.Instance.ArchivesVolees;
            return aLesArchives ? "[E] S'extraire" : "Il faut d'abord voler les archives";
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= extractRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        if (!GameState.Instance.ArchivesVolees)
        {
            Debug.Log("Tu n'as pas encore les archives !");
            return;
        }

        GameState.Instance.Victoire();
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, extractRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
