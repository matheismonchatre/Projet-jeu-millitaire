// ~70 lignes | Canvas du niveau
using UnityEngine;
using TMPro;

public class EndScreenUI : MonoBehaviour
{
    // Références : GameObject _panneauVictoire, _panneauDefaite ; TMP_Text _texteRaison ; SceneLoader _loader
    // string _nomMenu = "MainMenu"

    private void Start()
    {
        // Cacher les 2 panneaux ; s'abonner à OnGameWon / OnGameLost (dans Start, pas Awake)
    }

    private void OnDestroy()
    {
        // Se désabonner (obligatoire)
    }

    private void ShowVictory()
    {
        // Activer le panneau Victoire ; libérer le curseur
    }

    private void ShowDefeat(string raison)
    {
        // Activer le panneau Défaite ; afficher la raison ; libérer le curseur
    }

    public void OnRetryClicked()    { /* _loader.ReloadCurrent() */ }
    public void OnMenuClicked()     { /* _loader.LoadScene(_nomMenu) */ }
}
