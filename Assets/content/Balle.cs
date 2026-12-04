using UnityEngine;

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

        foreach (Collider c in GetComponentsInChildren<Collider>()) c.isTrigger = true;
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
        if (other.GetComponentInParent<Player_controler>() != null)
        {
            GameState.Instance.ToucheParBalle();
            Destroy(gameObject);
            return;
        }

        if (other.isTrigger) return;
        if (other.GetComponentInParent<GuardRoles>() != null) return;

        Destroy(gameObject);
    }
}