using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SlotUIAnimation : MonoBehaviour
{
    private Image m_image;
    private Color m_originalColor;
    private void Awake()
    {
        m_image = GetComponent<Image>();
        m_originalColor = m_image.color;
    }
    public void Highlight()
    {
        m_image.color = Color.yellow;
    }

    public void ResetColor()
    {
        m_image.color = m_originalColor;
    }
}
