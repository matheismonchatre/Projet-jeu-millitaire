using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrol : MonoBehaviour
{
    [Header("Points (à garder HORS du prefab / pas enfants du garde)")]
    [SerializeField] private Transform[] _points;
    [SerializeField] private float _tempsAttente = 1.5f;
    [SerializeField] private bool _allerRetour = false;
    [SerializeField] private bool _aleatoire = false;
    [SerializeField] private float _margeArrivee = 0.5f;

    [Header("Rotation sur Y")]
    [SerializeField] private float _vitesseRotation = 6f;
    [SerializeField] private Vector2 _delaiEntreRegards = new Vector2(3f, 6f); 
    [SerializeField] private float _angleRegard = 60f;    
    [SerializeField] private float _vitesseRegard = 120f; 
    [SerializeField] private float _dureeRegard = 1f;

    [Header("Debug")]
    [SerializeField] private bool _afficherLogs = true;

    private NavMeshAgent _agent;
    private int _index;
    private int _sens = 1;
    private bool _actif;
    private bool _enAttente;
    private bool _rotationExterne;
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
        _agent.updateRotation = false; 

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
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

    public void DefinirRotationExterne(bool valeur)
    {
        _rotationExterne = valeur;
        if (!valeur) _dirMarche = DirectionAvant();
    }

    private void Update()
    {
        if (!GameState.PartieEnCours) return; 

        if (!_rotationExterne) GererRotation();

        if (!_actif) return;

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

    private bool EstArrive()
    {
        if (_agent.pathPending) return false;

        float distance = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(_destination.x, _destination.z));

        if (distance <= _agent.stoppingDistance + _margeArrivee) return true;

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

    private void GererRotation()
    {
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