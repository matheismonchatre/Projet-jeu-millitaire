// ~50 lignes | OPTIONNEL | Canvas du niveau
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    // Références : GameObject _panneauPause ; SceneLoader _loader
    // bool _enPause

    private void Update()
    {
        // Si Échap : refuser si l'état est Won/Lost ; sinon TogglePause()
    }

    public void TogglePause()
    {
        // Inverser _enPause ; activer/cacher le panneau ; GameManager.SetPaused(...)
    }

    public void OnResumeClicked() { /* reprendre */ }
    public void OnMenuClicked()   { /* _loader.LoadScene("MainMenu") */ }
}
