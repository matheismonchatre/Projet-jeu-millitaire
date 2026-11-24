// ~80 lignes | Sur chaque garde (remplace patrol.cs)
using UnityEngine;
using UnityEngine.AI;

public class GuardPatrol : MonoBehaviour
{
    // Champs : Transform[] _points (hors prefab) ; float _tempsAttente ; bool _allerRetour
    // Privés : NavMeshAgent _agent ; int _index ; int _sens = 1 ; bool _actif ; float _timerAttente ; bool _enAttente

    private void Awake()
    {
        // Récupérer le NavMeshAgent
    }

    public void StartPatrol()
    {
        // _actif = true ; _agent.isStopped = false ; envoyer vers le point courant
    }

    public void StopPatrol()
    {
        // _actif = false
    }

    private void Update()
    {
        // Si !_actif : return
        // Si en attente : décompter ; sinon si arrivé (!pathPending && remainingDistance <= stoppingDistance + marge) : commencer l'attente
    }

    private void AllerAuPointSuivant()
    {
        // Calculer l'index (boucle ou aller-retour) ; SetDestination UNE seule fois
    }

    private void OnDrawGizmos()
    {
        // Relier les waypoints par des lignes
    }
}
