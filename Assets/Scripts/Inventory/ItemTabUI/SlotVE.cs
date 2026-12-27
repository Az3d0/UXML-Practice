using System;
using UnityEngine;
using UnityEngine.UIElements;

public class SlotVE<T> where T : ScriptableObject
{
    private T m_data;
    private VisualElement m_content;
    private VisualElement m_slot;

    public T Data => m_data;
    public VisualElement Content => m_content;
    public VisualElement Slot => m_slot;

    public SlotVE(
        VisualElement content, 
        VisualElement slot
        )
    {
        m_content = content;
        m_slot = slot;
        m_data = (T)content.dataSource;
    }


}

public static class HelperExtensions
{
    public static VisualElement GetFirstAncestorWithClass(this VisualElement element, string className)
    {
        if (element == null)
            return null;

        if (element.ClassListContains(className))
            return element;

        return element.parent.GetFirstAncestorWithClass(className);
    }
}