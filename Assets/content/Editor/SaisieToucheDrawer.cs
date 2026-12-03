using UnityEditor;
using UnityEngine;

// Ce script doit rester dans un dossier nommé "Editor".
[CustomPropertyDrawer(typeof(SaisieToucheAttribute))]
public class SaisieToucheDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.Enum)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        int id = GUIUtility.GetControlID(FocusType.Keyboard, position);
        Rect zone = EditorGUI.PrefixLabel(position, id, label);

        bool ecoute = GUIUtility.keyboardControl == id;
        Event e = Event.current;

        // On attend une touche
        if (ecoute && e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
        {
            if (e.keyCode != KeyCode.Escape) // Échap = annuler
            {
                int index = System.Array.IndexOf(property.enumNames, e.keyCode.ToString());
                if (index >= 0) property.enumValueIndex = index;
            }
            GUIUtility.keyboardControl = 0;
            e.Use();
            ecoute = false;
        }

        string texte = ecoute
            ? "Appuie sur une touche...  (Échap = annuler)"
            : property.enumDisplayNames[property.enumValueIndex];

        if (GUI.Button(zone, texte))
        {
            GUIUtility.keyboardControl = id; // on passe en mode écoute
        }
    }
}
