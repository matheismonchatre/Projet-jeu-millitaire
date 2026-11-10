using UnityEngine;

public class triggerBtn : MonoBehaviour
{
    [SerializeField] private Transform _Porte;
    [SerializeField] private Transform _targetB;
    [SerializeField] private Transform _targetP;
    [SerializeField] float _MaxDistance = 3.0f;

    public int segments = 32;
    private bool _joueurDansLaZone = false;

    private float _tempsPasseDansLaZone = 0f;
    private float _tempsRequis = 0.5f;
    private bool _porteOuverte = false;
    private bool _timerEnCours = false;
    private Quaternion _rotationInitialePorte;

    void Start()
    {
        if (_Porte != null)
        {
            _rotationInitialePorte = _Porte.rotation;
        }
    }

    void Update()
    {
        if (_targetB == null || _targetP == null || _Porte == null) return;

        float distance = Vector3.Distance(_targetB.position, _targetP.position);
        _joueurDansLaZone = (distance <= _MaxDistance);

        if (_joueurDansLaZone)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (_porteOuverte)
                {
                    FermerLaPorte();
                }
                else if (!_timerEnCours)
                {
                    _timerEnCours = true;
                    _tempsPasseDansLaZone = 0f;
                }
            }
        }
        else
        {
            if (_timerEnCours)
            {
                _timerEnCours = false;
                _tempsPasseDansLaZone = 0f;
            }
        }

        if (_timerEnCours && !_porteOuverte)
        {
            _tempsPasseDansLaZone += Time.deltaTime;

            if (_tempsPasseDansLaZone >= _tempsRequis)
            {
                OuvrirLaPorte();
            }
        }
    }

    void OuvrirLaPorte()
    {
        _porteOuverte = true;
        _timerEnCours = false;
        _Porte.rotation = _rotationInitialePorte * Quaternion.Euler(0, 90, 0);
    }

    void FermerLaPorte()
    {
        _porteOuverte = false;
        _timerEnCours = false;
        _tempsPasseDansLaZone = 0f;
        _Porte.rotation = _rotationInitialePorte;
    }

    private void OnDrawGizmos()
    {
        if (_targetB == null) return;

        if (_timerEnCours)
        {
            Gizmos.color = Color.yellow;
        }
        else if (_joueurDansLaZone || _porteOuverte)
        {
            Gizmos.color = Color.green;
        }
        else
        {
            Gizmos.color = Color.white;
        }

        Vector3 center = _targetB.position;
        float angleStep = (2f * Mathf.PI) / segments;
        Vector3 previousPoint = center + new Vector3(Mathf.Cos(0) * _MaxDistance, 0f, Mathf.Sin(0) * _MaxDistance);

        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = i * angleStep;

            float x = Mathf.Cos(currentAngle) * _MaxDistance;
            float z = Mathf.Sin(currentAngle) * _MaxDistance;

            Vector3 currentPoint = center + new Vector3(x, 0f, z);
            Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
    }
}
