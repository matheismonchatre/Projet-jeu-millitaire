using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Ce script doit rester dans un dossier nommé "Editor".
[CustomPropertyDrawer(typeof(NomPorteAttribute))]
public class NomPorteDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        List<string> noms = new List<string> { "(aucune)" };
        foreach (Porte p in UnityEngine.Object.FindObjectsByType<Porte>(FindObjectsSortMode.None))
        {
            if (!noms.Contains(p.NomPorte)) noms.Add(p.NomPorte);
        }

        string actuel = property.stringValue;
        if (!string.IsNullOrEmpty(actuel) && !noms.Contains(actuel)) noms.Add(actuel);

        int index = string.IsNullOrEmpty(actuel) ? 0 : noms.IndexOf(actuel);
        int nouveau = EditorGUI.Popup(position, label.text, index, noms.ToArray());

        if (nouveau != index)
        {
            property.stringValue = (nouveau == 0) ? "" : noms[nouveau];
        }
    }
}
