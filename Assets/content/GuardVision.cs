// ~130 lignes | Sur chaque garde (ne déplace rien)
using UnityEngine;

public class GuardVision : MonoBehaviour
{
    // Champs : Transform _joueur ; Collider _joueurCollider ; Transform _yeux ; LayerMask _masque (murs + joueur, pas le garde)
    // float _distNormale, _distAlerte, _fovNormal, _fovAlerte ; float _rayonContact ; float _intervalle = 0.1
    // Propriétés : bool CanSeePlayer { get; } ; Vector3 LastKnownPosition { get; } ; bool HasSeenPlayer { get; }
    // Privés : bool _alerte ; float _distActuelle, _fovActuel, _cosDemiFov ; float _prochainTest

    private void Awake()
    {
        // Appliquer les valeurs normales ; RecalculerFov()
    }

    private void Update()
    {
        // Toutes les _intervalle secondes : CanSeePlayer = TesterVision() ; si vu : mémoriser LastKnownPosition
    }

    public void SetAlert(bool alerte)
    {
        // Choisir distance/FOV alerte ou normaux ; RecalculerFov()
    }

    private void RecalculerFov()
    {
        // _cosDemiFov = Cos(fov/2 en radians)
    }

    private bool TesterVision()
    {
        // 1. Contact très proche -> true
        // 2. Distance (sqrMagnitude)  3. Angle (Dot, vecteurs aplatis en Y)  4. Raycast depuis les yeux
        return false;
    }

    public void ForgetPlayer()
    {
        // HasSeenPlayer = false
    }

    private void OnDrawGizmosSelected()
    {
        // Cercle + arc du cône (utiliser Application.isPlaying pour les valeurs) ; rouge si CanSeePlayer
    }
}
