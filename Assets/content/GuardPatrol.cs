using UnityEngine;
using UnityEngine.AI;

/// <summary>Fait circuler le garde entre des points, dans l'ordre, et le fait regarder sur les côtés de temps en temps.</summary>
[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrol : MonoBehaviour
{
    [Header("Points (à garder HORS du prefab / pas enfants du garde)")]
    [SerializeField] private Transform[] _points;
    [SerializeField] private float _tempsAttente = 1.5f;
    [SerializeField] private bool _allerRetour = false;
    [SerializeField] private bool _aleatoire = false; // activé par la state machine en alerte
    [SerializeField] private float _margeArrivee = 0.5f;

    [Header("Rotation sur Y")]
    [SerializeField] private float _vitesseRotation = 6f;
    [SerializeField] private Vector2 _delaiEntreRegards = new Vector2(3f, 6f); // min / max en secondes
    [SerializeField] private float _angleRegard = 60f;    // angle du coup d'oeil sur le côté
    [SerializeField] private float _vitesseRegard = 120f; // degrés par seconde
    [SerializeField] private float _dureeRegard = 1f;

    [Header("Debug")]
    [SerializeField] private bool _afficherLogs = true;

    private NavMeshAgent _agent;
    private int _index;
    private int _sens = 1;
    private bool _actif;
    private bool _enAttente;
    private float _timerAttente;
    private Vector3 _destination;

    // Rotation
    private Vector3 _dirMarche;
    private bool _regardeCote;
    private float _timerRegard;
    private float _offsetActuel;
    private float _offsetCible;

    public float VitesseDeBase { get; private set; }
    public float MultiplicateurVitesse { get; private set; } = 1f;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false; // on gère la rotation nous-mêmes (axe Y)
        VitesseDeBase = _agent.speed;

        _dirMarche = DirectionAvant();
        _timerRegard = Random.Range(_delaiEntreRegards.x, _delaiEntreRegards.y);
    }

    public void StartPatrol()
    {
        if (_points == null || _points.Length == 0)
        {
            Log("Aucun point de patrouille !");
            return;
        }

        _actif = true;
        _enAttente = false;
        _agent.isStopped = false;
        _agent.speed = VitesseDeBase * MultiplicateurVitesse;
        _dirMarche = DirectionAvant();
        AllerAuPoint(_index);
    }

    public void StopPatrol()
    {
        _actif = false;
    }

    public void SetAleatoire(bool valeur)
    {
        _aleatoire = valeur;
    }

    public void DefinirMultiplicateurVitesse(float multiplicateur)
    {
        MultiplicateurVitesse = multiplicateur;
        _agent.speed = VitesseDeBase * multiplicateur;
    }

    private void Update()
    {
        if (!_actif) return;

        GererRotation();

        if (_enAttente)
        {
            _timerAttente -= Time.deltaTime;
            if (_timerAttente <= 0f)
            {
                _enAttente = false;
                ChoisirPointSuivant();
                AllerAuPoint(_index);
            }
            return;
        }

        if (EstArrive())
        {
            _enAttente = true;
            _timerAttente = _tempsAttente;
        }
    }

    // Arrivé = assez près de la destination (plus fiable que remainingDistance seul)
    private bool EstArrive()
    {
        if (_agent.pathPending) return false;

        float distance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(_destination.x, _destination.z));

        if (distance <= _agent.stoppingDistance + _margeArrivee) return true;

        // Pas de chemin (point inaccessible) : on passe au suivant au lieu de rester bloqué
        if (!_agent.hasPath && _agent.velocity.sqrMagnitude < 0.01f)
        {
            Log("Chemin impossible vers le point " + _index + " : vérifie qu'il est sur le NavMesh. On passe au suivant.");
            return true;
        }

        return false;
    }

    private void AllerAuPoint(int index)
    {
        if (_points[index] == null)
        {
            Log("Le point " + index + " est vide dans la liste !");
            _destination = transform.position;
            return;
        }

        Vector3 cible = _points[index].position;

        // On colle le point sur le NavMesh le plus proche (évite les points un peu trop hauts / hors zone)
        if (NavMesh.SamplePosition(cible, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            cible = hit.position;
        }
        else
        {
            Log("Le point " + index + " (" + _points[index].name + ") est à plus de 3 m du NavMesh !");
        }

        _destination = cible;
        _agent.SetDestination(cible);
        Log("Direction le point " + index + " (" + _points[index].name + ")");
    }

    private void ChoisirPointSuivant()
    {
        if (_aleatoire)
        {
            // Mode alerte : point au hasard (différent du précédent)
            if (_points.Length > 1)
            {
                int nouveau;
                do { nouveau = Random.Range(0, _points.Length); } while (nouveau == _index);
                _index = nouveau;
            }
        }
        else if (_allerRetour)
        {
            if (_points.Length > 1)
            {
                if (_index + _sens >= _points.Length || _index + _sens < 0) _sens = -_sens;
                _index += _sens;
            }
        }
        else
        {
            _index = (_index + 1) % _points.Length;
        }
    }

    // Le garde s'oriente vers là où il marche, avec parfois un coup d'oeil sur le côté
    private void GererRotation()
    {
        // Coup d'oeil : attendre -> regarder -> revenir -> attendre...
        _timerRegard -= Time.deltaTime;
        if (_timerRegard <= 0f)
        {
            if (_regardeCote)
            {
                _regardeCote = false;
                _offsetCible = 0f;
                _timerRegard = Random.Range(_delaiEntreRegards.x, _delaiEntreRegards.y);
            }
            else
            {
                _regardeCote = true;
                _offsetCible = (Random.value < 0.5f ? -1f : 1f) * _angleRegard;
                _timerRegard = _dureeRegard;
            }
        }
        _offsetActuel = Mathf.MoveTowards(_offsetActuel, _offsetCible, _vitesseRegard * Time.deltaTime);

        // Direction de marche (on garde l'ancienne quand le garde est à l'arrêt)
        Vector3 vitesse = _agent.desiredVelocity;
        vitesse.y = 0f;
        if (vitesse.sqrMagnitude > 0.05f) _dirMarche = vitesse.normalized;

        Quaternion cible = Quaternion.LookRotation(_dirMarche) * Quaternion.Euler(0f, _offsetActuel, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, cible, _vitesseRotation * Time.deltaTime);
    }

    private Vector3 DirectionAvant()
    {
        Vector3 v = transform.forward;
        v.y = 0f;
        return v.sqrMagnitude < 0.0001f ? Vector3.forward : v.normalized;
    }

    private void Log(string message)
    {
        if (_afficherLogs) Debug.Log("[Garde " + name + "] " + message);
    }

    private void OnDrawGizmosSelected()
    {
        if (_points == null || _points.Length == 0) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < _points.Length; i++)
        {
            if (_points[i] == null) continue;
            Gizmos.DrawSphere(_points[i].position, 0.2f);

            int suivant = i + 1;
            if (suivant >= _points.Length)
            {
                if (_allerRetour) continue;
                suivant = 0;
            }
            if (_points[suivant] != null)
                Gizmos.DrawLine(_points[i].position, _points[suivant].position);
        }
    }
}
