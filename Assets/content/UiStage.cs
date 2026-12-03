using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Gère les canvas : menu, HUD, pause, victoire, défaite.</summary>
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
    [SerializeField] private Button _boutonLeave;          // menu : quitter
    [SerializeField] private Button _boutonContinue;       // pause : continuer
    [SerializeField] private Button _boutonRelancer;       // pause : relancer
    [SerializeField] private Button _boutonQuitterPause;   // pause : quitter

    [Header("HUD")]
    [SerializeField] private TMP_Text _texteVies;          // "Vies : 3"
    [SerializeField] private TMP_Text _texteArchives;      // "Voler les archives" (devient vert une fois fait)
    [SerializeField] private Color _couleurArchivesAFaire = Color.white;
    [SerializeField] private Color _couleurArchivesFait = Color.green;
    [SerializeField] private TMP_Text _texteInteraction;   // "[E] Pirater..."

    [Header("Écrans de fin")]
    [SerializeField] private TMP_Text _texteVictoire;
    [SerializeField] private TMP_Text _texteDefaite;       // affiche la raison du game over
    [SerializeField] private float _delaiRetourMenu = 10f;

    private float _timerFin;
    private bool _retourDemande;

    private void Awake()
    {
        // Branche les boutons par code : pas besoin de les relier dans OnClick
        if (_boutonStart != null) _boutonStart.onClick.AddListener(() => GameState.Instance.LancerPartie());
        if (_boutonLeave != null) _boutonLeave.onClick.AddListener(() => GameState.Instance.Quitter());
        if (_boutonContinue != null) _boutonContinue.onClick.AddListener(() => GameState.Instance.Reprendre());
        if (_boutonRelancer != null) _boutonRelancer.onClick.AddListener(() => GameState.Instance.RelancerPartie());
        if (_boutonQuitterPause != null) _boutonQuitterPause.onClick.AddListener(() => GameState.Instance.Quitter());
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

        // Échap : pause / reprise
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (etat == EtatJeu.EnCours) GameState.Instance.Pauser();
            else if (etat == EtatJeu.Pause) GameState.Instance.Reprendre();
        }

        // Écrans de fin : retour menu après 10 s ou avec Espace
        if ((etat == EtatJeu.Victoire || etat == EtatJeu.Defaite) && !_retourDemande)
        {
            _timerFin += Time.unscaledDeltaTime; // unscaled car le jeu est gelé (timeScale = 0)
            if (Input.GetKeyDown(KeyCode.Space) || _timerFin >= _delaiRetourMenu)
            {
                _retourDemande = true;
                GameState.Instance.RetourMenu();
            }
        }

        // HUD : texte d'interaction
        if (etat == EtatJeu.EnCours && _texteInteraction != null && Player_controler.Instance != null)
        {
            _texteInteraction.text = Player_controler.Instance.PromptActuel;
        }
    }

    private void AfficherEtat(EtatJeu etat)
    {
        Activer(_canvasMenu, etat == EtatJeu.Menu);
        Activer(_canvasHud, etat == EtatJeu.EnCours || etat == EtatJeu.Pause);
        Activer(_canvasPause, etat == EtatJeu.Pause);
        Activer(_canvasVictoire, etat == EtatJeu.Victoire);
        Activer(_canvasDefaite, etat == EtatJeu.Defaite);

        _timerFin = 0f;
        RafraichirHud();

        if (etat == EtatJeu.Victoire && _texteVictoire != null) _texteVictoire.text = GameState.Instance.RaisonFin;
        if (etat == EtatJeu.Defaite && _texteDefaite != null) _texteDefaite.text = GameState.Instance.RaisonFin;
    }

    private void SurChangementVies(int restantes, int max) { RafraichirHud(); }
    private void SurChangementArchives(bool volees) { RafraichirHud(); }

    // Met à jour "Vies : X" et la couleur du texte des archives
    private void RafraichirHud()
    {
        if (GameState.Instance == null) return;

        if (_texteVies != null)
        {
            _texteVies.text = "Vies : " + GameState.Instance.ViesRestantes;
        }

        if (_texteArchives != null)
        {
            _texteArchives.text = "Voler les archives";
            _texteArchives.color = GameState.Instance.ArchivesVolees ? _couleurArchivesFait : _couleurArchivesAFaire;
        }
    }

    private void Activer(GameObject objet, bool actif)
    {
        if (objet != null) objet.SetActive(actif);
    }
}
