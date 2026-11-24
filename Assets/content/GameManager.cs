// ~70 lignes | Objet vide "GameManager" dans Level01
using System;
using UnityEngine;

public enum GameState { Playing, Paused, Won, Lost }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private string _objectifDepart = "Vole l'archive";
    [SerializeField] private string _objectifExtraction = "Retourne à la voiture";
    public GameState _etat = GameState.Playing; 
    public bool _archiveVolee;
    public string _objectif;
    public string _raisonDefaite;
    public string RaisonDefaite;
    public event Action OnGameWon;
    public event Action<string> OnGameLost;
    public event Action<string> OnObjectiveChanged;
    public static bool EnJeu => Instance == null || Instance._etat == GameState.Playing;
    public static bool Termine => Instance != null && (Instance._etat == GameState.Won || Instance._etat == GameState.Lost);



    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1;
        _objectif = _objectifDepart;
    }

    private void Start()
    {
        // Définir l'objectif de départ ("Vole l'archive") et prévenir l'UI
    }

    public void CollectArchive()
    {
        if (_etat != GameState.Playing || _archiveVolee) return;
        _archiveVolee = true;
        SetObjective(_objectifExtraction);
    }

    public void WinGame()
    {
        if (_etat != GameState.Playing || !_archiveVolee) return;
        _etat = GameState.Won;
        Time.timeScale = 0f;
        OnGameWon?.Invoke();
    }

    public void LoseGame(string raison)
    {
        if (_etat != GameState.Playing) return; 
        _etat = GameState.Lost;
        RaisonDefaite = raison;
        Time.timeScale = 0f;
        OnGameLost?.Invoke(raison);
    }

    public void SetPaused(bool pause)
    {
        if (_etat == GameState.Won || _etat == GameState.Lost) return;
        _etat = pause ? GameState.Paused : GameState.Playing;
        Time.timeScale = pause ? 0f : 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // recharger la scène active (ou déléguer à SceneLoader)
    }
    private void SetObjective(string texte)
    {
        _objectif = texte;
        OnObjectiveChanged?.Invoke(texte);
    }
}
