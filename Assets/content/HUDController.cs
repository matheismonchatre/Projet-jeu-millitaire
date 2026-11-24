// ~90 lignes | Canvas du niveau (affichage uniquement, aucune décision de jeu)
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    // Références Inspector : Image[] _iconesVies ; TMP_Text _texteObjectif
    GameObject _panneauInvite ;
    TMP_Text _texteInvite;
    GameObject _panneauProgression ;
    //Image _barreProgression(Type = Filled);
    // Couleurs : _couleurPossible, _couleurImpossible

    private void Start()
    {
        // Cacher invite et barre ; s'abonner à GameManager.OnObjectiveChanged
    }

    private void OnDestroy()
    {
        // Se désabonner de l'événement
    }

    public void SetLives(int vies)
    {
        // Boucler sur _iconesVies : actif si index < vies
    }

    public void SetObjective(string texte)
    {
        // Mettre à jour _texteObjectif
    }

    public void ShowPrompt(string texte, bool possible)
    {
        // Activer le panneau, écrire le texte, colorer selon "possible"
    }

    public void HidePrompt()
    {
        // Désactiver le panneau d'invite
    }

    public void SetProgress(float t)
    {
        // fillAmount = Clamp01(t) ; afficher la barre si t > 0, sinon la cacher
    }
}
