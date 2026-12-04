using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Musiques")]
    [SerializeField] private AudioClip _musiqueMenu;
    [SerializeField] private AudioClip _musiqueJeu;
    [SerializeField, Range(0f, 1f)] private float _volumeMusique = 0.5f;

    [Header("Alerte (archives volées)")]
    [SerializeField] private AudioClip _sonAlerte;
    [SerializeField, Range(0f, 1f)] private float _volumeAlerte = 0.7f;
    [SerializeField] private bool _alerteEnBoucle = true;

    private AudioSource _sourceMusique;
    private AudioSource _sourceAlerte;

    private void Awake()
    {
        Instance = this;

        _sourceMusique = gameObject.AddComponent<AudioSource>();
        _sourceMusique.loop = true;
        _sourceMusique.playOnAwake = false;
        _sourceMusique.spatialBlend = 0f;              
        _sourceMusique.ignoreListenerPause = true;     

        _sourceAlerte = gameObject.AddComponent<AudioSource>();
        _sourceAlerte.playOnAwake = false;
        _sourceAlerte.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        GameState.OnEtatChange += SurChangementEtat;
        GameState.OnArchivesChange += SurChangementArchives;
    }

    private void OnDisable()
    {
        GameState.OnEtatChange -= SurChangementEtat;
        GameState.OnArchivesChange -= SurChangementArchives;
    }

    private void OnDestroy()
    {
        AudioListener.pause = false;
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (GameState.Instance != null) SurChangementEtat(GameState.Instance.Etat);
    }

    private void SurChangementEtat(EtatJeu etat)
    {
        AudioListener.pause = (etat != EtatJeu.EnCours);

        switch (etat)
        {
            case EtatJeu.Menu:
                ArreterAlerte();
                JouerMusique(_musiqueMenu);
                break;

            case EtatJeu.EnCours:
                JouerMusique(_musiqueJeu); 
                break;

            case EtatJeu.Victoire:
            case EtatJeu.Defaite:
                ArreterAlerte();
                _sourceMusique.Stop();
                break;
        }
    }

    private void SurChangementArchives(bool volees)
    {
        if (volees) LancerAlerte();
        else ArreterAlerte();
    }

    private void JouerMusique(AudioClip clip)
    {
        if (clip == null)
        {
            _sourceMusique.Stop();
            return;
        }

        if (_sourceMusique.clip == clip && _sourceMusique.isPlaying) return;

        _sourceMusique.clip = clip;
        _sourceMusique.volume = _volumeMusique;
        _sourceMusique.Play();
    }

    private void LancerAlerte()
    {
        if (_sonAlerte == null) return;

        _sourceAlerte.clip = _sonAlerte;
        _sourceAlerte.volume = _volumeAlerte;
        _sourceAlerte.loop = _alerteEnBoucle;
        _sourceAlerte.Play();
        Debug.Log("[Audio] Alerte lancée");
    }

    private void ArreterAlerte()
    {
        if (_sourceAlerte != null) _sourceAlerte.Stop();
    }

    public static void JouerSon3D(AudioClip clip, Vector3 position, float volume = 1f, float distanceMax = 25f)
    {
        if (clip == null) return;

        GameObject objet = new GameObject("Son3D_" + clip.name);
        objet.transform.position = position;

        AudioSource source = objet.AddComponent<AudioSource>();
        Configurer3D(source, 1f, distanceMax);
        source.clip = clip;
        source.volume = volume;
        source.Play();

        Destroy(objet, clip.length + 0.2f);
    }

    public static AudioSource CreerSource3D(GameObject objet, float distanceMin, float distanceMax, bool boucle)
    {
        AudioSource source = objet.AddComponent<AudioSource>();
        Configurer3D(source, distanceMin, distanceMax);
        source.loop = boucle;
        return source;
    }

    private static void Configurer3D(AudioSource source, float distanceMin, float distanceMax)
    {
        source.playOnAwake = false;
        source.spatialBlend = 1f;                      
        source.rolloffMode = AudioRolloffMode.Linear;  
        source.minDistance = distanceMin;
        source.maxDistance = distanceMax;
    }
}
