// ~70 lignes | Sur le PIVOT parent de la porte (objet vide à la charnière)
using UnityEngine;
using UnityEngine.AI;

public class DoorController : MonoBehaviour
{
    // Champs : float _angleOuverture = 90 ; float _vitesse ; bool _verrouillee ; NavMeshObstacle _obstacle
    // Privés : Quaternion _rotFermee, _rotOuverte ; bool _ouverte ; Quaternion _cible

    private void Start()
    {
        // Mémoriser localRotation fermée, calculer la rotation ouverte
    }

    private void Update()
    {
        // RotateTowards(localRotation -> _cible, _vitesse * Time.deltaTime)
    }

    public void Open()   { /* si !_verrouillee : _cible = ouverte ; _obstacle.carving = false */ }
    public void Close()  { /* _cible = fermée ; _obstacle.carving = true */ }
    public void Toggle() { /* selon _ouverte */ }
    public void Unlock() { /* _verrouillee = false */ }
}
