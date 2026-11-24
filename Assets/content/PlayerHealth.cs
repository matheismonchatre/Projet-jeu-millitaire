// ~60 lignes | Sur le Player
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Champs : int _viesMax = 3 ; int _viesActuelles ; float _dureeInvulnerabilite = 1 ; float _prochainDegatPossible
    // Références : HUDController _hud ; (feedback) Renderer _rendu ou Image _flashRouge

    private void Start()
    {
        // _viesActuelles = _viesMax ; _hud.SetLives(_viesMax)
    }

    public void TakeHit()
    {
        // Sortir si invulnérable (Time.time < _prochainDegatPossible) ou déjà mort
        // -1 vie ; _hud.SetLives ; si 0 : GameManager.LoseGame("Touché par 3 balles")
        // sinon : démarrer l'invulnérabilité + feedback
    }

    private void FeedbackDegat()
    {
        // Clignotement ou flash rouge (coroutine ou timer)
    }
}
