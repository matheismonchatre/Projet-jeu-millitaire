// ~180 lignes | Garde tireur (+ GuardVision, GuardPatrol, NavMeshAgent)
using UnityEngine;
using UnityEngine.AI;

public class ShooterGuard : MonoBehaviour
{
    private enum State { Patrol, Aim, Shoot, Search }

    // Champs : float _delaiVisee, _cadenceTir, _portee, _dispersionDeg, _vitesseRotation, _dureeRecherche
    // Références : Transform _bouche ; LayerMask _masqueTir ; GuardVision _vision ; GuardPatrol _patrouille ; NavMeshAgent _agent
    // Optionnel : LineRenderer/Particle _effetTir ; AudioSource _son ; GameObject _prefabBalle (si projectiles)
    // Privés : State _etat ; float _timerVisee, _prochainTir, _timerRecherche ; PlayerHealth _santeJoueur

    private void Awake()
    {
        // Récupérer les composants ; désactiver agent.updateRotation si rotation manuelle
    }

    private void Start()
    {
        // ChangeState(State.Patrol)
    }

    private void Update()
    {
        // switch (_etat) { UpdatePatrol / UpdateAim / UpdateShoot / UpdateSearch }
    }

    private void ChangeState(State nouvel)
    {
        // Entrée : isStopped, StartPatrol/StopPatrol, reset timers
    }

    private void UpdatePatrol() { /* si vu -> Aim */ }
    private void UpdateAim()    { /* TournerVersJoueur ; si perdu -> Search ; timer fini -> Shoot */ }
    private void UpdateShoot()  { /* TournerVersJoueur ; si perdu -> Search ; si cooldown OK -> Tirer() */ }
    private void UpdateSearch() { /* aller à LastKnownPosition, attendre, retour Patrol ; si vu -> Aim */ }

    private void TournerVersJoueur()
    {
        // Direction aplatie en Y ; RotateTowards
    }

    private void Tirer()
    {
        // Direction + dispersion ; Raycast depuis _bouche ; si joueur touché : TakeHit()
        // Effet visuel + son MÊME si raté ; mettre à jour _prochainTir
    }
}
