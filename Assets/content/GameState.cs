using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EtatJeu { Menu, EnCours, Pause, Victoire, Defaite }

public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }

    public static event Action<EtatJeu> OnEtatChange;
    public static event Action<int, int> OnViesChange;   
    public static event Action<bool> OnArchivesChange;

    private static bool s_relancerDirectement;

    [SerializeField] private int _viesMax = 3;

    public EtatJeu Etat { get; private set; } = EtatJeu.Menu;
    public bool EnCours => Etat == EtatJeu.EnCours;
    public bool ArchivesVolees { get; private set; }
    public int ViesMax => _viesMax;
    public int ViesRestantes => _viesMax - _touches;
    public string RaisonFin { get; private set; } = "";

    private int _touches;

    public static bool PartieEnCours => Instance == null || Instance.EnCours;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 0f; 
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f; 
        }
    }

    private void Start()
    {
        if (s_relancerDirectement)
        {
            s_relancerDirectement = false;
            LancerPartie();
        }
        else
        {
            ChangerEtat(EtatJeu.Menu);
        }
    }

    private void ChangerEtat(EtatJeu nouvelEtat)
    {
        Etat = nouvelEtat;
        Time.timeScale = (nouvelEtat == EtatJeu.EnCours) ? 1f : 0f;
        OnEtatChange?.Invoke(nouvelEtat);
    }

    // ---------- Déroulement de la partie ----------

    public void LancerPartie()
    {
        if (Etat == EtatJeu.EnCours) return; 
        _touches = 0;
        ArchivesVolees = false;
        RaisonFin = "";
        ChangerEtat(EtatJeu.EnCours);
        OnViesChange?.Invoke(ViesRestantes, _viesMax);
        OnArchivesChange?.Invoke(false);
    }

    public void Pauser()
    {
        if (Etat == EtatJeu.EnCours) ChangerEtat(EtatJeu.Pause);
    }

    public void Reprendre()
    {
        if (Etat == EtatJeu.Pause) ChangerEtat(EtatJeu.EnCours);
    }

    // ---------- Victoire / Défaite ----------

    public void ArchivesRecuperees()
    {
        ArchivesVolees = true;
        OnArchivesChange?.Invoke(true);
        Debug.Log("Archives volées ! Rejoins la zone d'extraction.");
    }

    public void Victoire()
    {
        if (Etat != EtatJeu.EnCours) return;
        RaisonFin = "Mission réussie !";
        ChangerEtat(EtatJeu.Victoire);
    }

    public void GameOver(string raison)
    {
        if (Etat != EtatJeu.EnCours) return;
        RaisonFin = raison;
        ChangerEtat(EtatJeu.Defaite);
    }

    public void ToucheParBalle()
    {
        if (Etat != EtatJeu.EnCours) return;

        _touches++;
        OnViesChange?.Invoke(ViesRestantes, _viesMax);

        if (ViesRestantes <= 0)
        {
            GameOver("Tu as été touché " + _viesMax + " fois.");
        }
    }

    // ---------- Alerte générale : les gardes passent en mode aléatoire ----------

    public void LancerAlerte(Vector3 positionArchives)
    {
        foreach (GuardStateMachine garde in FindObjectsByType<GuardStateMachine>(FindObjectsSortMode.None))
        {
            garde.PasserEnAlerte();

            if (garde.EstALInterieur)
            {
                garde.RejoindreSalleArchives(positionArchives);
            }
        }
    }

    // ---------- Scène ----------

    public void RelancerPartie()
    {
        s_relancerDirectement = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RetourMenu()
    {
        s_relancerDirectement = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}