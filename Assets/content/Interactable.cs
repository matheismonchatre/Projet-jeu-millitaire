// ~60 lignes | Sur chaque bouton / terminal / archive
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour, IInteractable
{
    // Champs : string _prompt ; float _holdDuration ; bool _actif = true ; bool _usageUnique
    // bool _necessiteArchive (condition) ; string _messageImpossible
    // UnityEvent _onInteract ; UnityEvent _onFailed (optionnel)

    public string Prompt => null;          // renvoyer _prompt (ou _messageImpossible si !CanInteract)
    public float HoldDuration => 0f;       // renvoyer _holdDuration
    public bool CanInteract => false;      // _actif ET condition (ex. GameManager.Instance.ArchiveVolee)

    public void Interact()
    {
        // Si !CanInteract : _onFailed.Invoke() ; return
        // _onInteract.Invoke() ; si _usageUnique : _actif = false
    }

    public void SetActive(bool valeur)
    {
        // Permet d'activer/verrouiller depuis un autre UnityEvent (terminal -> bouton)
    }
}
