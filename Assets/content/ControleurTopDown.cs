using TMPro;
using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class ControleurTopDown : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Rigidbody _rb;
    private Vector3 _inputVector;
    private void Awake()
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
        if (_rb == null)
        {
            _rb = gameObject.AddComponent<Rigidbody>();
        }
        if (!TryGetComponent<Rigidbody>(out _rb))
        {
            _rb = gameObject.AddComponent<Rigidbody>();

        }
    }
    private void Update()
    {
        _inputVector = new Vector3(Input.GetAxis("Horizontal"),0f, Input.GetAxis("Vertical"));
    }
    private void FixedUpdate()
    {
        //_inputVector.Normalize();
        //Vector3 normInputVector = _inputVector.normalized;
        Vector3 boundedInputVector = Vector3.ClampMagnitude(_inputVector, 1f);

        //_rb.MovePosition(_rb.position + boundedInputVector * _speed * Time.fixedDeltaTime);
        _rb.linearVelocity = boundedInputVector * _speed;
    }
    //private void OnCollisionEnter(Collision collision)
    //{
    //    // 1. Récupère le point de contact physique avec le mur
    //    ContactPoint contact = collision.contacts[0];

    //    // 2. Calcule une direction de recul opposée à la face du mur touchée
    //    Vector3 directionRebond = new Vector3(contact.normal.x, 0f, contact.normal.z).normalized;

    //    // 3. Téléporte instantanément le personnage légèrement en arrière
    //    _rb.position += directionRebond * 0.5f;
    //}
}
