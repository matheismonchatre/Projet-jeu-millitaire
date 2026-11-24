// ~40 lignes | OPTIONNEL | Statique ou objet vide
using System;
using UnityEngine;

public static class AlertManager
{
    // static event Action<Vector3> OnPlayerSpotted

    public static void Signal(Vector3 position)
    {
        // OnPlayerSpotted?.Invoke(position)
    }

    // Côté garde : s'abonner dans OnEnable, se désabonner dans OnDisable
    // Réaction : si distance < X, passer en Search vers "position" (PAS directement en Chase)
}
