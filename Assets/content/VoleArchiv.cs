using System.Collections;
using UnityEngine;

public class VoleArchiv : MonoBehaviour, IInteractable
{
    [Header("Zone et Gizmo (Cercle)")]
    [SerializeField] private float volRange = 2.5f;
    [SerializeField] private Color gizmoIdleColor = Color.magenta;
    [SerializeField] private Color gizmoPlayerInsideColor = Color.green;

    [Header("Vol")]
    [SerializeField] private float volDuration = 10f;
    [SerializeField] private bool declencheAlerte = true; 
    [SerializeField] private GameObject objetArchive;     

    private bool _isStealing;
    private bool _alreadyStolen;
    private float _progress;
    private Transform _playerTransform;

    public string InteractionPrompt
    {
        get
        {
            if (_alreadyStolen) return "";
            if (_isStealing) return "Récupération des archives... reste dans la zone";
            return Player_controler.Prompt("Voler les archives");
        }
    }

    public bool CanInteract(GameObject interactor)
    {
        if (_alreadyStolen) return false;
        return Player_controler.DistanceHorizontale(transform.position, interactor.transform.position) <= volRange;
    }

    public void Interact(GameObject interactor)
    {
        if (_isStealing || !CanInteract(interactor)) return;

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
                Player_controler.FinProgression();
                yield break;
            }

            timer += Time.deltaTime;
            _progress = timer / volDuration;
            Player_controler.DefinirProgression(_progress);
            yield return null;
        }

        _isStealing = false;
        _alreadyStolen = true;
        Player_controler.FinProgression();

        if (objetArchive != null) objetArchive.SetActive(false);

        GameState.Instance.ArchivesRecuperees();
        if (declencheAlerte) GameState.Instance.LancerAlerte(transform.position); 
    }

    private void OnDrawGizmos()
    {
        Player_controler.DrawZoneJoueur(transform.position, volRange, gizmoIdleColor, gizmoPlayerInsideColor);
    }
}