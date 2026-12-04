using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiStage : MonoBehaviour
{
    [Header("Canvas (GameObjects)")]
    [SerializeField] private GameObject _canvasMenu;
    [SerializeField] private GameObject _canvasHud;
    [SerializeField] private GameObject _canvasPause;
    [SerializeField] private GameObject _canvasVictoire;
    [SerializeField] private GameObject _canvasDefaite;

    [Header("Boutons")]
    [SerializeField] private Button _boutonStart;
    [SerializeField] private Button _boutonLeave;        
    [SerializeField] private Button _boutonContinue;      
    [SerializeField] private Button _boutonRelancer;      
    [SerializeField] private Button _boutonQuitterPause;   

    [Header("HUD : vies")]
    [SerializeField] private TMP_Text _texteVies;         

    [Header("HUD : interaction (touche + action)")]
    [SerializeField] private GameObject _panneauInteraction; 
    [SerializeField] private TMP_Text _texteInteraction;     

    [Header("HUD : barre de progression (piratage, vol, extraction)")]
    [SerializeField] private GameObject _panneauPiratage;    
    [SerializeField] private Slider _sliderPiratage;
    [SerializeField] private TMP_Text _textePiratage;       

    [Header("HUD : mission affichée sur le côté (après le briefing)")]
    [SerializeField] private GameObject _panneauMission;     
    [SerializeField] private TMP_Text _texteTitreMission;
    [SerializeField] private TMP_Text _texteMission1;        
    [SerializeField] private TMP_Text _texteMission2;        
    [SerializeField] private Color _couleurMissionAFaire = Color.white;
    [SerializeField] private Color _couleurMissionFaite = Color.green;

    [Header("Présentation de la mission (au début, au centre)")]
    [SerializeField] private GameObject _panneauBriefing;    
    [SerializeField] private TMP_Text _texteBriefing;
    [SerializeField] private float _dureeBriefing = 5f;

    [Header("Textes de la mission")]
    [SerializeField] private string _titreMission = "Mission : vol d'archives";
    [SerializeField, TextArea] private string _descriptionMission = "Infiltre le bâtiment, vole les archives puis rejoins la zone d'extraction sans te faire repérer.";
    [SerializeField] private string _mission1 = "Voler les archives";
    [SerializeField] private string _mission2 = "Rejoindre la zone d'extraction";

    [Header("Écrans de fin")]
    [SerializeField] private TMP_Text _texteVictoire;
    [SerializeField] private TMP_Text _texteDefaite;       
    [SerializeField] private float _dureeTransitionVictoire = 1.5f; 
    [SerializeField] private float _delaiRetourMenu = 10f;

    private float _timerFin;
    private bool _retourDemande;
    private bool _briefingTermine;
    private EtatJeu _dernierEtat = EtatJeu.Menu;
    private Coroutine _routineBriefing;
    private Coroutine _routineFondu;

    private void Awake()
    {
        if (_boutonStart != null) _boutonStart.onClick.AddListener(() => GameState.Instance.LancerPartie());
        if (_boutonLeave != null) _boutonLeave.onClick.AddListener(() => GameState.Instance.Quitter());
        if (_boutonContinue != null) _boutonContinue.onClick.AddListener(() => GameState.Instance.Reprendre());
        if (_boutonRelancer != null) _boutonRelancer.onClick.AddListener(() => GameState.Instance.RelancerPartie());
        if (_boutonQuitterPause != null) _boutonQuitterPause.onClick.AddListener(() => GameState.Instance.Quitter());

        if (_sliderPiratage != null)
        {
            _sliderPiratage.interactable = false;
            _sliderPiratage.minValue = 0f;
            _sliderPiratage.maxValue = 1f;
            _sliderPiratage.value = 0f;
        }
    }

    private void OnEnable()
    {
        GameState.OnEtatChange += AfficherEtat;
        GameState.OnViesChange += SurChangementVies;
        GameState.OnArchivesChange += SurChangementArchives;
    }

    private void OnDisable()
    {
        GameState.OnEtatChange -= AfficherEtat;
        GameState.OnViesChange -= SurChangementVies;
        GameState.OnArchivesChange -= SurChangementArchives;
    }

    private void Start()
    {
        if (GameState.Instance != null) AfficherEtat(GameState.Instance.Etat);
    }

    private void Update()
    {
        if (GameState.Instance == null) return;
        EtatJeu etat = GameState.Instance.Etat;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (etat == EtatJeu.EnCours) GameState.Instance.Pauser();
            else if (etat == EtatJeu.Pause) GameState.Instance.Reprendre();
        }

        if ((etat == EtatJeu.Victoire || etat == EtatJeu.Defaite) && !_retourDemande)
        {
            _timerFin += Time.unscaledDeltaTime; 
            if (Input.GetKeyDown(KeyCode.Space) || _timerFin >= _delaiRetourMenu)
            {
                _retourDemande = true;
                GameState.Instance.RetourMenu();
            }
        }

        MettreAJourInteraction(etat);
    }

    private void MettreAJourInteraction(EtatJeu etat)
    {
        bool enJeu = etat == EtatJeu.EnCours;
        string prompt = Player_controler.Instance != null ? Player_controler.Instance.PromptActuel : "";

        float progression = Player_controler.ProgressionAction;
        bool barreActive = enJeu && progression >= 0f && _sliderPiratage != null;

        if (_panneauPiratage != null) _panneauPiratage.SetActive(barreActive);
        else if (_sliderPiratage != null) _sliderPiratage.gameObject.SetActive(barreActive);

        if (barreActive)
        {
            _sliderPiratage.value = progression;
            if (_textePiratage != null) _textePiratage.text = prompt;
        }

        bool texteSurLaBarre = barreActive && _textePiratage != null;
        bool afficher = enJeu && !string.IsNullOrEmpty(prompt) && !texteSurLaBarre;

        GameObject cible = _panneauInteraction != null
            ? _panneauInteraction
            : (_texteInteraction != null ? _texteInteraction.gameObject : null);

        if (cible != null) cible.SetActive(afficher);
        if (afficher && _texteInteraction != null) _texteInteraction.text = prompt;
    }

    private void AfficherEtat(EtatJeu etat)
    {
        Activer(_canvasMenu, etat == EtatJeu.Menu);
        Activer(_canvasHud, etat == EtatJeu.EnCours || etat == EtatJeu.Pause);
        Activer(_canvasPause, etat == EtatJeu.Pause);
        Activer(_canvasVictoire, etat == EtatJeu.Victoire);
        Activer(_canvasDefaite, etat == EtatJeu.Defaite);

        _timerFin = 0f;

        if (etat == EtatJeu.EnCours && _dernierEtat != EtatJeu.Pause && _dernierEtat != EtatJeu.EnCours)
        {
            _briefingTermine = false;
            if (_routineBriefing != null) StopCoroutine(_routineBriefing);
            _routineBriefing = StartCoroutine(RoutineBriefing());
        }

        if (etat != EtatJeu.EnCours && etat != EtatJeu.Pause)
        {
            if (_routineBriefing != null) StopCoroutine(_routineBriefing);
            Activer(_panneauBriefing, false);
        }

        if (_routineFondu != null) StopCoroutine(_routineFondu);
        if (etat == EtatJeu.Victoire && _canvasVictoire != null)
        {
            _routineFondu = StartCoroutine(FonduVictoire());
        }

        _dernierEtat = etat;
        RafraichirHud();

        if (etat == EtatJeu.Victoire && _texteVictoire != null) _texteVictoire.text = GameState.Instance.RaisonFin;
        if (etat == EtatJeu.Defaite && _texteDefaite != null) _texteDefaite.text = GameState.Instance.RaisonFin;
    }

    private IEnumerator RoutineBriefing()
    {
        Activer(_panneauMission, false);

        if (_texteBriefing != null) _texteBriefing.text = _titreMission + "\n\n" + _descriptionMission;
        Activer(_panneauBriefing, true);

        yield return new WaitForSeconds(_dureeBriefing); 

        Activer(_panneauBriefing, false);
        _briefingTermine = true;
        Activer(_panneauMission, true);
        _routineBriefing = null;
    }
    private IEnumerator FonduVictoire()
    {
        CanvasGroup groupe = _canvasVictoire.GetComponent<CanvasGroup>();
        if (groupe == null) groupe = _canvasVictoire.AddComponent<CanvasGroup>();

        groupe.alpha = 0f;
        float temps = 0f;

        while (temps < _dureeTransitionVictoire)
        {
            temps += Time.unscaledDeltaTime;
            groupe.alpha = Mathf.Clamp01(temps / _dureeTransitionVictoire);
            yield return null;
        }

        groupe.alpha = 1f;
        _routineFondu = null;
    }

    private void SurChangementVies(int restantes, int max) { RafraichirHud(); }
    private void SurChangementArchives(bool volees) { RafraichirHud(); }

    private void RafraichirHud()
    {
        if (GameState.Instance == null) return;

        if (_texteVies != null)
        {
            _texteVies.text = "Vies : " + GameState.Instance.ViesRestantes;
        }

        Activer(_panneauMission, _briefingTermine);

        bool archivesVolees = GameState.Instance.ArchivesVolees;

        if (_texteTitreMission != null) _texteTitreMission.text = _titreMission;

        if (_texteMission1 != null)
        {
            _texteMission1.text = _mission1;
            _texteMission1.color = archivesVolees ? _couleurMissionFaite : _couleurMissionAFaire;
        }

        if (_texteMission2 != null)
        {
            _texteMission2.text = _mission2;
            _texteMission2.color = _couleurMissionAFaire;
            _texteMission2.gameObject.SetActive(archivesVolees); 
        }
    }

    private void Activer(GameObject objet, bool actif)
    {
        if (objet != null) objet.SetActive(actif);
    }
}
