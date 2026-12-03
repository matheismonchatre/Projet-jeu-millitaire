using UnityEngine;

/// <summary>Balle du tireur. Prefab : sphère petite + SphereCollider (Is Trigger) + ce script.</summary>
[RequireComponent(typeof(Rigidbody))]
public class Balle : MonoBehaviour
{
    [SerializeField] private float _vitesse = 12f;
    [SerializeField] private float _dureeDeVie = 5f;

    private void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void Start()
    {
        Destroy(gameObject, _dureeDeVie);
    }

    private void Update()
    {
        transform.position += transform.forward * _vitesse * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Touche le joueur
        if (other.GetComponentInParent<Player_controler>() != null)
        {
            GameState.Instance.ToucheParBalle();
            Destroy(gameObject);
            return;
        }

        // On ignore les zones (triggers) et les gardes
        if (other.isTrigger) return;
        if (other.GetComponentInParent<GuardRoles>() != null) return;

        // Mur ou autre obstacle
        Destroy(gameObject);
    }
}
