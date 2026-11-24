// ~15 lignes | Interface (pas de MonoBehaviour)
public interface IInteractable
{
    string Prompt { get; }       // Texte affiché ("Pirater le terminal")
    float HoldDuration { get; }  // 0 = instantané, sinon durée en secondes
    bool CanInteract { get; }    // false = invite grisée
    void Interact();             // Action déclenchée
    // Optionnel plus tard : void OnFocus(); void OnUnfocus();
}
