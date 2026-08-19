using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public class HierarchyCheckbox
{
    static HierarchyCheckbox()
    {
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
    }

    static void OnHierarchyGUI(int instanceID, Rect selectionRect)
    {
        GameObject obj = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
        if (obj == null) return;

        Rect toggleRect = new Rect(
            selectionRect.xMax - 18,
            selectionRect.y,
            18,
            selectionRect.height
        );

        bool newActive = EditorGUI.Toggle(toggleRect, obj.activeSelf);

        if (newActive != obj.activeSelf)
        {
            Undo.RecordObject(obj, "Toggle Active State");
            obj.SetActive(newActive);
            EditorUtility.SetDirty(obj);
        }
    }
}