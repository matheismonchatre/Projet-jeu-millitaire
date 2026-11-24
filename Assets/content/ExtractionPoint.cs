using UnityEngine;

public class ExtractionPoint : MonoBehaviour
{
    [SerializeField] private Transform _joueur;
    [SerializeField] private Transform _centreZone;
    [SerializeField] private HUDController _hud;
    [SerializeField] private float _maxDistance = 3.0f;
    [SerializeField] private float _delaiVictoire = 1.5f;
    [SerializeField] private float _delaiMessage = 2f;
    [SerializeField] private string _messageBloque = "Il faut d'abord voler l'archive";
    [SerializeField] private string _messageExtraction = "Extraction en cours...";
    [SerializeField] private int _segments = 32;

    private float _temps;
    private bool _joueurDansLaZone;
    private bool _extractionEnCours;
    private bool _extractionTerminee;

    private void Start()
    {
        if (_hud == null) _hud = FindFirstObjectByType<HUDController>();

        // Secours si le joueur n'a pas été glissé dans l'Inspector
        if (_joueur == null)
        {
            ControleurTopDown controleur = FindFirstObjectByType<ControleurTopDown>();
            if (controleur != null) _joueur = controleur.transform;
        }
    }

    private void Update()
    {
        if (!GameManager.EnJeu || GameManager.Instance == null || _joueur == null)
        {
            ResetExtraction();
            return;
        }

        Vector3 origine = GetOrigineZone();
        float distance = Vector3.Distance(origine, _joueur.position);
        bool etaitDansLaZone = _joueurDansLaZone;
        _joueurDansLaZone = distance <= _maxDistance;

        if (!_joueurDansLaZone)
        {
            if (etaitDansLaZone)
            {
                ResetExtraction();
            }
            return;
        }

        _extractionEnCours = true;
        _temps += Time.deltaTime;

        if (!GameManager.Instance._archiveVolee)
        {
            _extractionEnCours = false;
            if (_temps >= _delaiMessage && _hud != null)
            {
                _hud.ShowPrompt(_messageBloque, false);
            }
            return;
        }

        if (_hud != null)
        {
            _hud.ShowPrompt(_messageExtraction, true);
            _hud.SetProgress(_temps / _delaiVictoire);
        }

        if (_temps >= _delaiVictoire)
        {
            _extractionTerminee = true;
            _extractionEnCours = false;
            if (_hud != null) _hud.SetProgress(0f);
            GameManager.Instance.WinGame();
        }
    }

    private void ResetExtraction()
    {
        _temps = 0f;
        _extractionEnCours = false;
        if (_hud != null)
        {
            _hud.HidePrompt();
            _hud.SetProgress(0f);
        }
    }

    private Vector3 GetOrigineZone()
    {
        return _centreZone != null ? _centreZone.position : transform.position;
    }

    private void OnDrawGizmos()
    {
        if (_extractionTerminee)
        {
            Gizmos.color = Color.green;
        }
        else if (_extractionEnCours)
        {
            Gizmos.color = Color.yellow;
        }
        else if (_joueurDansLaZone)
        {
            Gizmos.color = Color.cyan;
        }
        else
        {
            Gizmos.color = Color.white;
        }

        Vector3 center = GetOrigineZone();
        int safeSegments = Mathf.Max(8, _segments);
        float angleStep = (2f * Mathf.PI) / safeSegments;
        Vector3 previousPoint = center + new Vector3(Mathf.Cos(0f) * _maxDistance, 0f, Mathf.Sin(0f) * _maxDistance);

        for (int i = 1; i <= safeSegments; i++)
        {
            float currentAngle = i * angleStep;
            float x = Mathf.Cos(currentAngle) * _maxDistance;
            float z = Mathf.Sin(currentAngle) * _maxDistance;

            Vector3 currentPoint = center + new Vector3(x, 0f, z);
            Gizmos.DrawLine(previousPoint, currentPoint);
            previousPoint = currentPoint;
        }
    }
}