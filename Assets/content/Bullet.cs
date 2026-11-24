// ~40 lignes | OPTIONNEL | Prefab Bullet (Rigidbody + collider Is Trigger)
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Champs : float _vitesse ; float _dureeVie = 3 ; GameObject _tireur (à ignorer)

    private void Start()
    {
        // Destroy(gameObject, _dureeVie)
    }

    private void Update()
    {
        // Avancer (ou utiliser la vélocité du Rigidbody)
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignorer le tireur ; si joueur : TakeHit() ; si mur/joueur : Destroy
    }

    public void Init(GameObject tireur)
    {
        // Mémoriser qui a tiré
    }
}
