// ~25 lignes | Utilitaire, branchable sur les OnClick des boutons
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string nom)
    {
        //Time.timeScale = 1 AVANT ;
        Time.timeScale = 1  ;
        SceneManager.LoadScene(nom);
    }

    public void ReloadCurrent()
    {
        Time.timeScale = 1 ;
        SceneManager.GetActiveScene();
    }

    public void Quit()
    {
        Application.Quit() ; //#if UNITY_EDITOR : arrêter le mode Play
    }
}
