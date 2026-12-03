using System.Collections;
using UnityEngine;

/// <summary>Zone des archives : reste 10 s dedans après avoir appuyé sur E pour les voler.</summary>
public class VoleArchiv : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float volRange = 2.5f;
    [SerializeField] private Color gizmoIdleColor = Color.magenta;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Vol")]
    [SerializeField] private float volDuration = 10f;
    [SerializeField] private bool declencheAlerte = true; // les gardes passent en mode aléatoire
    [SerializeField] private GameObject objetArchive;     // disparaît une fois volé (optionnel)

    private bool _isStealing;
    private bool _alreadyStolen;
    private float _progress;
    private Transform _playerTransform;

    public string InteractionPrompt
    {
        get
        {
            if (_alreadyStolen) return "Archives volées";
            if (_isStealing) return "Récupération... " + Mathf.RoundToInt(_progress * 100f) + "%";
            return "[E] Voler les archives";
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_alreadyStolen || _isStealing) return false;
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= volRange;
    }

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;

        _playerTransform = interactor.transform;
        StartCoroutine(VolRoutine());
    }

    private IEnumerator VolRoutine()
    {
        _isStealing = true;
        _progress = 0f;
        float timer = 0f;

        while (timer < volDuration)
        {
            if (_playerTransform == null ||
                Player_controler.DistanceHorizontale(_playerTransform.position, transform.position) > volRange)
            {
                Debug.Log("Vol annulé : tu as quitté la zone !");
                _isStealing = false;
                _progress = 0f;
                yield break;
            }

            timer += Time.deltaTime;
            _progress = timer / volDuration;
            yield return null;
        }

        _isStealing = false;
        _alreadyStolen = true;

        if (objetArchive != null) objetArchive.SetActive(false);

        GameState.Instance.ArchivesRecuperees();
        if (declencheAlerte) GameState.Instance.LancerAlerte();
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, volRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}
