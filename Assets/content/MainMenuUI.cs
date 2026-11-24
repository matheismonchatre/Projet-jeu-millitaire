// ~30 lignes | Scène MainMenu, sur le Canvas
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    // Références :
    SceneLoader _loader ; 
    GameObject _panneauOptions ;
    //Slider _volume (optionnel)
    // Const/champ :
    string _nomSceneJeu = "Level01";

    private void Start()
    {
        Cursor.visible = true ; 
        //Cursor.lockState = none ;
        Time.timeScale = 1;
        // Cacher le panneau Options
    }

    public void OnPlayClicked() { _loader.LoadScene(_nomSceneJeu); }
    public void OnOptionsClicked() { /* afficher/masquer le panneau Options */ }
    public void OnQuitClicked()    { _loader.Quit(); }
    //public void OnVolumeChanged(float valeur) { /* AudioListener.volume = valeur */ }
}
