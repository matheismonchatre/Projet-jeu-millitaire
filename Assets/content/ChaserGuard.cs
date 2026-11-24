// ~150 lignes | Garde poursuivant (+ GuardVision, GuardPatrol, NavMeshAgent)
using UnityEngine;
using UnityEngine.AI;

public class ChaserGuard : MonoBehaviour
{
    private enum State { Patrol, Chase, Search }

    // Champs : float _vitesseNormale, _vitesseChasse ; float _distanceCapture = 1 ; float _dureeRecherche = 4 ; float _intervalleDestination = 0.2
    // Références : GuardVision _vision ; GuardPatrol _patrouille ; NavMeshAgent _agent ; Transform _joueur
    // Privés : State _etat ; float _timerRecherche ; float _prochainSetDestination ; bool _arriveDerniere

    private void Awake()
    {
        // Récupérer les composants
    }

    private void Start()
    {
        // ChangeState(State.Patrol)
    }

    private void Update()
    {
        // Si partie finie : arrêter l'agent et return
        // VerifierCapture() ; switch (_etat) { UpdatePatrol / UpdateChase / UpdateSearch }
    }

    private void ChangeState(State nouvel)
    {
        // Code d'ENTRÉE une seule fois : vitesse, SetAlert, StartPatrol/StopPatrol, destination, timers
    }

    private void UpdatePatrol() { /* si CanSeePlayer -> Chase */ }
    private void UpdateChase()  { /* SetDestination(joueur) à intervalle ; si !CanSeePlayer -> Search */ }
    private void UpdateSearch() { /* si CanSeePlayer -> Chase ; attendre l'arrivée puis timer -> Patrol */ }

    private void VerifierCapture()
    {
        // Distance au joueur < _distanceCapture -> GameManager.LoseGame("Attrapé par un garde")
    }
}
