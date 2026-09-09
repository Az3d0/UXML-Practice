using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class InventoryUI : MonoBehaviour
{
    private UIDocument m_uiDocument;
    private List<VisualElement> m_dragabbles = new List<VisualElement>();
    private void OnEnable()
    {
        m_uiDocument = GetComponent<UIDocument>();

        VisualElement root = m_uiDocument.rootVisualElement;

        m_dragabbles = root.Query<VisualElement>(className: "draggable").ToList();

        foreach (VisualElement element in m_dragabbles)
        {
            element.AddManipulator(new SimpleDragManipulator(element));
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

