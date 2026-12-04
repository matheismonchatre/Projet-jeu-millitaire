using UnityEngine;
using UnityEngine.AI;

public enum EtatGarde { Patrouille, Alerte, Action, Recherche }

[RequireComponent(typeof(GuardPatrol), typeof(GuardRoles), typeof(NavMeshAgent))]
public class GuardStateMachine : MonoBehaviour
{
    [Header("Position du garde")]
    [Tooltip("Coche si ce garde est à l'intérieur du bâtiment : au vol des archives, il se dirige vers la salle des archives.")]
    [SerializeField] private bool _estALInterieur = false;

    [Header("Mode alerte")]
    [SerializeField] private float _multiplicateurVitesseAlerte = 1.05f; 
    [SerializeField] private float _multiplicateurConeAlerte = 1.3f;     

    [Header("Perte du joueur")]
    [SerializeField] private float _delaiPerte = 3f; 

    [Header("Recherche")]
    [SerializeField] private float _rayonRecherche = 5f;    
    [SerializeField] private int _nbPointsRecherche = 3;    
    [SerializeField] private float _attenteRecherche = 1.5f; 

    [Header("Debug")]
    [SerializeField] private bool _afficherLogs = true;

    private GuardPatrol _patrol;
    private GuardRoles _roles;
    private NavMeshAgent _agent;

    private EtatGarde _etat;
    private bool _alerte;
    private float _timerPerte;
    private bool _gele;

    private Vector3 _centreRecherche;
    private Vector3 _destinationRecherche;
    private int _pointsVisites;
    private bool _enAttentePoint;
    private float _timerAttentePoint;

    public EtatGarde Etat => _etat;
    public bool EstALInterieur => _estALInterieur;

    private void Awake()
    {
        _patrol = GetComponent<GuardPatrol>();
        _roles = GetComponent<GuardRoles>();
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        ChangerEtat(EtatGarde.Patrouille);
    }

    private void Update()
    {
        if (!GameState.PartieEnCours)
        {
            Geler(true);
            return;
        }
        Geler(false);

        switch (_etat)
        {
            case EtatGarde.Patrouille:
            case EtatGarde.Alerte:
                if (_roles.VoitJoueur()) ChangerEtat(EtatGarde.Action);
                break;

            case EtatGarde.Action:
                _roles.UpdateAction();

                if (_roles.ConnaitPosition())
                {
                    _timerPerte = 0f;
                }
                else
                {
                    _timerPerte += Time.deltaTime;
                    if (_timerPerte >= _delaiPerte) ChangerEtat(EtatGarde.Recherche);
                }
                break;

            case EtatGarde.Recherche:
                if (_roles.VoitJoueur()) ChangerEtat(EtatGarde.Action);
                else UpdateRecherche();
                break;
        }
    }

    private void Geler(bool geler)
    {
        if (geler == _gele) return;
        _gele = geler;
        _agent.isStopped = geler; 
    }

    public void PasserEnAlerte()
    {
        _alerte = true;

        if (_etat == EtatGarde.Patrouille) ChangerEtat(EtatGarde.Alerte);
        else AppliquerMultiplicateurs();
    }

    private void ChangerEtat(EtatGarde nouvelEtat)
    {
        if (_etat == EtatGarde.Action) _roles.SortirAction();

        _etat = nouvelEtat;
        _timerPerte = 0f;
        AppliquerMultiplicateurs();
        if (_afficherLogs) Debug.Log("[Garde " + name + "] État : " + nouvelEtat);

        switch (nouvelEtat)
        {
            case EtatGarde.Patrouille:
                _patrol.SetAleatoire(false);
                _patrol.StartPatrol();
                break;

            case EtatGarde.Alerte:
                _patrol.SetAleatoire(true);
                _patrol.StartPatrol();
                break;

            case EtatGarde.Action:
                _patrol.StopPatrol();
                _roles.EntrerAction();
                break;

            case EtatGarde.Recherche:
                _patrol.StopPatrol();
                DemarrerRecherche();
                break;
        }
    }

    private void AppliquerMultiplicateurs()
    {
        _patrol.DefinirMultiplicateurVitesse(_alerte ? _multiplicateurVitesseAlerte : 1f);
        _roles.MultiplicateurAlerte = _alerte ? _multiplicateurConeAlerte : 1f;
    }

    public void RejoindreSalleArchives(Vector3 position)
    {
        if (_etat == EtatGarde.Action) return; 

        if (_afficherLogs) Debug.Log("[Garde " + name + "] se dirige vers la salle des archives.");
        _roles.DefinirDernierePosition(position);
        ChangerEtat(EtatGarde.Recherche);
    }

    // ---------- Bruit : un garde qui poursuit le joueur appelle ses collègues ----------

    public static void EmettreBruit(Vector3 position, float rayon, GuardStateMachine emetteur)
    {
        foreach (GuardStateMachine garde in FindObjectsByType<GuardStateMachine>(FindObjectsSortMode.None))
        {
            if (garde == emetteur) continue;

            if (Player_controler.DistanceHorizontale(garde.transform.position, position) <= rayon)
            {
                garde.EntendreBruit(position);
            }
        }
    }

    public void EntendreBruit(Vector3 position)
    {
        if (_etat == EtatGarde.Action) return;
        if (GameState.Instance != null && !GameState.Instance.EnCours) return;

        if (_afficherLogs) Debug.Log("[Garde " + name + "] a entendu un bruit.");
        _roles.DefinirDernierePosition(position);
        ChangerEtat(EtatGarde.Recherche);
    }

    // ---------- Recherche autour du dernier endroit connu ----------

    private void DemarrerRecherche()
    {
        _pointsVisites = 0;
        _enAttentePoint = false;
        _agent.isStopped = false;

        _centreRecherche = _roles.DernierePosition;
        AllerVers(_centreRecherche);
    }

    private void UpdateRecherche()
    {
        if (_agent.pathPending) return;

        if (_enAttentePoint)
        {
            _timerAttentePoint -= Time.deltaTime;
            if (_timerAttentePoint <= 0f)
            {
                _enAttentePoint = false;

                if (_pointsVisites >= _nbPointsRecherche)
                {
                    ChangerEtat(_alerte ? EtatGarde.Alerte : EtatGarde.Patrouille);
                    return;
                }

                _pointsVisites++;
                AllerVers(PointAleatoireAutour(_centreRecherche));
            }
            return;
        }

        if (ArriveARecherche())
        {
            _enAttentePoint = true;
            _timerAttentePoint = _attenteRecherche;
        }
    }

    private bool ArriveARecherche()
    {
        float distance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(_destinationRecherche.x, _destinationRecherche.z));

        if (distance <= _agent.stoppingDistance + 0.6f) return true;

        return !_agent.hasPath && _agent.velocity.sqrMagnitude < 0.01f;
    }

    private Vector3 PointAleatoireAutour(Vector3 centre)
    {
        Vector2 hasard = Random.insideUnitCircle * _rayonRecherche;
        return new Vector3(centre.x + hasard.x, centre.y, centre.z + hasard.y);
    }

    private void AllerVers(Vector3 point)
    {
        if (NavMesh.SamplePosition(point, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            point = hit.position;
        }

        _destinationRecherche = point;
        _agent.SetDestination(point);
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && _etat == EtatGarde.Recherche)
        {
            Player_controler.DrawCircleXZ(_centreRecherche, _rayonRecherche, Color.magenta, 30);
        }
    }
}