using UnityEngine;
using UnityEngine.Events;

public class PressBTN : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float pressRange = 2f;
    [SerializeField] private Color gizmoIdleColor = Color.cyan;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Bouton")]
    [SerializeField] private string actionNom = "Appuyer sur le bouton";
    [SerializeField] private bool oneUseOnly = true;

    [Header("Matériau")]
    [SerializeField] private Renderer buttonRenderer;
    [SerializeField] private Material pressedMaterial;

    [Header("Porte à ouvrir (choisir son nom dans la liste)")]
    [SerializeField, NomPorte] private string nomPorte;

    [Header("Actions en plus (optionnel)")]
    [SerializeField] private UnityEvent onPressed;

    private bool _alreadyPressed;

    public string InteractionPrompt => _alreadyPressed ? "" : Player_controler.Prompt(actionNom);

    public bool CanInteract(GameObject interactor)
    {
        if (_alreadyPressed && oneUseOnly) return false;
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= pressRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        Debug.Log("[PressBTN] '" + name + "' pressé");
        _alreadyPressed = true;

        if (buttonRenderer != null && pressedMaterial != null)
        {
            buttonRenderer.material = pressedMaterial;

            Porte.OuvrirParNom(nomPorte);
            onPressed?.Invoke();
        }
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, pressRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
