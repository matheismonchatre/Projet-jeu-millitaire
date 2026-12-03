using UnityEngine;

public enum EtatGarde { Patrouille, Alerte, Action }

/// <summary>
/// Le "cerveau" du garde :
/// Patrouille (points dans l'ordre) -> Action (a vu le joueur : rôle Sentinelle/Tireur)
/// Alerte (après le vol des archives) : points au hasard, cône +30 %, vitesse +5 %.
/// </summary>
[RequireComponent(typeof(GuardPatrol), typeof(GuardRoles))]
public class GuardStateMachine : MonoBehaviour
{
    [Header("Mode alerte")]
    [SerializeField] private float _multiplicateurVitesseAlerte = 1.05f; // +5 %
    [SerializeField] private float _multiplicateurConeAlerte = 1.3f;     // cône plus grand

    [Header("Perte du joueur")]
    [SerializeField] private float _delaiPerte = 2f; // secondes sans voir le joueur avant de revenir

    private GuardPatrol _patrol;
    private GuardRoles _roles;
    private EtatGarde _etat;
    private bool _alerte;
    private float _timerPerte;

    public EtatGarde Etat => _etat;

    private void Awake()
    {
        _patrol = GetComponent<GuardPatrol>();
        _roles = GetComponent<GuardRoles>();
    }

    private void Start()
    {
        ChangerEtat(EtatGarde.Patrouille);
    }

    private void Update()
    {
        if (GameState.Instance != null && !GameState.Instance.EnCours) return;

        switch (_etat)
        {
            case EtatGarde.Patrouille:
            case EtatGarde.Alerte:
                if (_roles.VoitJoueur()) ChangerEtat(EtatGarde.Action);
                break;

            case EtatGarde.Action:
                _roles.UpdateAction();

                if (_roles.ConnaitPosition())
                {
                    _timerPerte = 0f;
                }
                else
                {
                    _timerPerte += Time.deltaTime;
                    if (_timerPerte >= _delaiPerte)
                    {
                        ChangerEtat(_alerte ? EtatGarde.Alerte : EtatGarde.Patrouille);
                    }
                }
                break;
        }
    }

    // Appelé par GameState.LancerAlerte()
    public void PasserEnAlerte()
    {
        _alerte = true;
        if (_etat != EtatGarde.Action) ChangerEtat(EtatGarde.Alerte);
        else AppliquerMultiplicateurs();
    }

    private void ChangerEtat(EtatGarde nouvelEtat)
    {
        if (_etat == EtatGarde.Action) _roles.SortirAction();

        _etat = nouvelEtat;
        _timerPerte = 0f;
        AppliquerMultiplicateurs();

        switch (nouvelEtat)
        {
            case EtatGarde.Patrouille:
                _patrol.SetAleatoire(false);
                _patrol.StartPatrol();
                break;

            case EtatGarde.Alerte:
                _patrol.SetAleatoire(true);
                _patrol.StartPatrol();
                break;

            case EtatGarde.Action:
                _patrol.StopPatrol();
                _roles.EntrerAction();
                break;
        }
    }

    private void AppliquerMultiplicateurs()
    {
        _patrol.DefinirMultiplicateurVitesse(_alerte ? _multiplicateurVitesseAlerte : 1f);
        _roles.MultiplicateurAlerte = _alerte ? _multiplicateurConeAlerte : 1f;
    }
}
