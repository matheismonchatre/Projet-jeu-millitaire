using UnityEngine;

// Une interface ne peut pas contenir de champs ([SerializeField], [Header]...).
// Ces champs sont maintenant dans chaque script qui l'utilise (HackScreen, etc.).
public interface IInteractable
{
    string InteractionPrompt { get; }
    bool CanInteract(GameObject interactor);
    void Interact(GameObject interactor);
}
