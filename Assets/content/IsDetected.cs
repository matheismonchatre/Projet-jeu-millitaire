using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using static UnityEditor.PlayerSettings;
using static UnityEngine.GraphicsBuffer;

public class IsDetected : MonoBehaviour
{
    [SerializeField] private Transform _targetP;
    [SerializeField] private Transform _targetG;

    // MODIFICATIONS : Remplacement de la distance et de l'angle uniques par des valeurs normales et des valeurs de chasse
    [SerializeField] float _MaxDistanceNormale = 3.0f;
    [SerializeField] float _MaxDistanceChasse = 6.0f;
    private float _MaxDistanceActuelle;

    [SerializeField] float fieldOfViewDegreesNormal = 110f;
    [SerializeField] float fieldOfViewDegreesChasse = 150f;
    private float _fovActuel;

    float cosHalfFov;

    private bool _isCurrentlyDetected = false;

    [SerializeField] private LayerMask layerMask;
    [SerializeField] private Collider _playerCollider;

    [SerializeField] private float vitesseNormale = 3.5f;
    [SerializeField] private float vitesseChasse = 7.0f;
    private NavMeshAgent _gardeAgent;

    [SerializeField] private Transform[] pointsDePatrouille;
    private int indexPatrouilleActuel = 0;

    void Awake()
    {
        // AJOUT : Initialisation des valeurs par défaut au démarrage
        _MaxDistanceActuelle = _MaxDistanceNormale;
        _fovActuel = fieldOfViewDegreesNormal;
        RecalculerFov();

        if (_playerCollider == null && _targetP != null)
        {
            _playerCollider = _targetP.GetComponent<Collider>();
        }

        if (_targetG != null)
        {
            _gardeAgent = _targetG.GetComponent<NavMeshAgent>();
        }
    }

    // AJOUT : Petite fonction pour recalculer le cosinus de l'angle dès que le FOV change
    void RecalculerFov()
    {
        cosHalfFov = Mathf.Cos(_fovActuel * 0.5f * Mathf.Deg2Rad);
    }

    private void Update()
    {
        Vector3 PosiGard = _targetG.transform.position;
        Vector3 PosiPlayer = _targetP.transform.position;
        Vector3 offset = PosiPlayer - PosiGard;

        // MODIFICATION : Utilisation de la distance actuelle (qui augmente en mode chasse)
        if (offset.sqrMagnitude < _MaxDistanceActuelle * _MaxDistanceActuelle)
        {
            Vector3 directionVersJoueur = offset.normalized;
            Vector3 pointSurLeBordDuPlayer = _playerCollider.ClosestPoint(PosiGard);
            Vector3 offset2 = pointSurLeBordDuPlayer - PosiGard;
            float distanceBordP = offset2.magnitude;

            Debug.DrawRay(transform.position, directionVersJoueur * distanceBordP, Color.green);
            _isCurrentlyDetected = PlayerIsDetected(PosiGard, PosiPlayer);
        }
        else
        {
            _isCurrentlyDetected = false;
        }

        GererComportementGarde();
    }

    void GererComportementGarde()
    {
        if (_gardeAgent == null) return;

        if (_isCurrentlyDetected)
        {
            _gardeAgent.speed = vitesseChasse;
            _gardeAgent.SetDestination(_targetP.position);

            // AJOUT : Augmente la portée et l'angle du cône de vision pendant la chasse
            _MaxDistanceActuelle = _MaxDistanceChasse;
            _fovActuel = fieldOfViewDegreesChasse;
            RecalculerFov();
        }
        else
        {
            _gardeAgent.speed = vitesseNormale;
            ExecuterPatrouille();

            // AJOUT : Réduit la portée et l'angle aux valeurs normales lorsque le joueur s'échappe
            _MaxDistanceActuelle = _MaxDistanceNormale;
            _fovActuel = fieldOfViewDegreesNormal;
            RecalculerFov();
        }
    }

    void ExecuterPatrouille()
    {
        if (pointsDePatrouille.Length == 0) return;

        _gardeAgent.SetDestination(pointsDePatrouille[indexPatrouilleActuel].position);

        if (!_gardeAgent.pathPending && _gardeAgent.remainingDistance < 0.5f)
        {
            indexPatrouilleActuel = (indexPatrouilleActuel + 1) % pointsDePatrouille.Length;
        }
    }

    bool PlayerIsDetected(Vector3 posiEnemi, Vector3 posiPlayer)
    {
        Vector3 directionRegard = _targetG.forward;
        Vector3 directionVersJoueur = (posiPlayer - posiEnemi).normalized;

        float dotProduct = Vector3.Dot(directionRegard, directionVersJoueur);

        if (dotProduct >= cosHalfFov)
        {
            RaycastHit hit;
            // MODIFICATION : Utilisation de _MaxDistanceActuelle pour le Raycast
            if (Physics.Raycast(transform.position, directionVersJoueur, out hit, _MaxDistanceActuelle, layerMask))
            {
                if (hit.transform == _targetP)
                {
                    Debug.DrawRay(posiEnemi, directionVersJoueur * hit.distance, Color.red);
                    return true;
                }
                else
                {
                    Debug.DrawRay(posiEnemi, directionVersJoueur * hit.distance, Color.yellow);
                }
            }
            else
            {
                // MODIFICATION : Utilisation de _MaxDistanceActuelle
                Debug.DrawRay(transform.position, directionVersJoueur * _MaxDistanceActuelle, Color.yellow);
            }
        }
        ;

        return false;
    }
    public int segments = 32;

    private void OnDrawGizmos()
    {
        if (_targetG == null) return;

        Vector3 center = _targetG.position;

        Gizmos.color = _isCurrentlyDetected ? Color.red : Color.yellow;

        float angleStep = (2f * Mathf.PI) / segments;
        // MODIFICATION : Les Gizmos dessinent désormais le grand ou le petit cercle selon la situation
        Vector3 previousPoint = center + new Vector3(Mathf.Cos(0) * _MaxDistanceActuelle, 0f, Mathf.Sin(0) * _MaxDistanceActuelle);

        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = i * angleStep;

            float x = Mathf.Cos(currentAngle) * _MaxDistanceActuelle;
            float z = Mathf.Sin(currentAngle) * _MaxDistanceActuelle;

            Vector3 currentPoint = center + new Vector3(x, 0f, z);
            Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
        Gizmos.color = _isCurrentlyDetected ? Color.red : new Color(1f, 0.92f, 0.016f, 0.4f);

        // MODIFICATION : Les lignes du cône s'adaptent en temps réel à l'angle actuel (_fovActuel) et à la distance actuelle
        Vector3 leftDir = Quaternion.Euler(0, -_fovActuel * 0.5f, 0) * _targetG.forward;
        Vector3 rightDir = Quaternion.Euler(0, _fovActuel * 0.5f, 0) * _targetG.forward;

        Gizmos.DrawLine(center, center + leftDir * _MaxDistanceActuelle);
        Gizmos.DrawLine(center, center + rightDir * _MaxDistanceActuelle);
    }
}

