// ~120 lignes | Sur le Player | Script le plus délicat
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    // Champs : float _rayon ; LayerMask _layerInteractable ; HUDController _hud
    // Privés : IInteractable _cible ; float _tempsMaintenu ; bool _actionTerminee ; Collider[] _buffer = new Collider[8]

    private void Update()
    {
        // 1. IInteractable nouvelle = TrouverPlusProche()
        // 2. Si la cible a changé : ChangerCible(nouvelle)
        // 3. Si _cible == null : return
        // 4. Mettre à jour l'invite : _hud.ShowPrompt(...)
        // 5. GererTouche()
    }

    private IInteractable TrouverPlusProche()
    {
        // OverlapSphereNonAlloc ; garder le collider le plus proche ; GetComponentInParent<IInteractable>
        return null;
    }

    private void ChangerCible(IInteractable nouvelle)
    {
        // Reset _tempsMaintenu, _actionTerminee ; cacher invite/barre ; _cible = nouvelle
    }

    private void GererTouche()
    {
        // Si !CanInteract : reset et return
        // HoldDuration == 0 : GetKeyDown(E) -> Interact()
        // Sinon : GetKey(E) cumule Time.deltaTime, SetProgress ; à 100% -> Interact + _actionTerminee = true
        // Relâchement de E : ResetMaintien()
    }

    private void ResetMaintien()
    {
        // _tempsMaintenu = 0 ; _actionTerminee = false ; _hud.SetProgress(0)
    }

    private void OnDrawGizmosSelected()
    {
        // Dessiner la sphère d'interaction
    }
}
