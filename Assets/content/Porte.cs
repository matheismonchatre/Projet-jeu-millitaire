using System.Collections.Generic;
using UnityEngine;

/// <summary>Porte qui s'ouvre en tournant sur Y. À mettre sur le PIVOT (charnière). Chaque porte a un nom.</summary>
public class Porte : MonoBehaviour
{
    private static readonly List<Porte> s_portes = new List<Porte>();

    [Header("Identité")]
    [SerializeField] private string _nomPorte = "Porte1";

    [Header("Ouverture (rotation sur Y)")]
    [SerializeField] private Vector3 _rotationOuverte = new Vector3(0f, 90f, 0f); // essaie -90 si elle s'ouvre dans l'autre sens
    [SerializeField] private float _vitesseOuverture = 2.5f;

    private Quaternion _rotationFermee;
    private Quaternion _rotationCible;
    private bool _ouvre;

    public string NomPorte => string.IsNullOrEmpty(_nomPorte) ? gameObject.name : _nomPorte;

    private void OnEnable() { s_portes.Add(this); }
    private void OnDisable() { s_portes.Remove(this); }

    private void Awake()
    {
        _rotationFermee = transform.localRotation;
        _rotationCible = _rotationFermee * Quaternion.Euler(_rotationOuverte);
    }

    // Ouvre toutes les portes qui portent ce nom (utilisé par PressBTN et HackScreen)
    public static bool OuvrirParNom(string nom)
    {
        if (string.IsNullOrEmpty(nom))
        {
            Debug.LogWarning("[Porte] Aucun nom de porte choisi sur le bouton / l'écran.");
            return false;
        }

        bool trouvee = false;
        foreach (Porte p in s_portes)
        {
            if (p.NomPorte == nom)
            {
                p.Ouvrir();
                trouvee = true;
            }
        }

        if (!trouvee) Debug.LogWarning("[Porte] Aucune porte active nommée '" + nom + "' dans la scène.");
        return trouvee;
    }

    public void Ouvrir()
    {
        Debug.Log("[Porte] Ouverture de '" + NomPorte + "'");
        _ouvre = true;
    }

    private void Update()
    {
        if (!_ouvre) return;

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            _rotationCible,
            Time.deltaTime * _vitesseOuverture
        );

        if (Quaternion.Angle(transform.localRotation, _rotationCible) < 0.1f)
        {
            transform.localRotation = _rotationCible;
            _ouvre = false;
        }
    }
}
