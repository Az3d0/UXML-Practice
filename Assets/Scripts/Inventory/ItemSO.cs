using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "ItemSO", menuName = "New Item")]
public class ItemSO : ScriptableObject
{
    [SerializeField, DontCreateProperty] private string m_name;
    [SerializeField, DontCreateProperty] private Sprite m_icon;
    [SerializeField, DontCreateProperty] private GameObject m_placablePrefab;
    [SerializeField, DontCreateProperty] private GameObject m_indicatorPrefab;

    [SerializeField, DontCreateProperty] private string m_description;
    [SerializeField, DontCreateProperty] private int m_amount;

    public StyleBackground UIBackground => new StyleBackground(m_icon);

    [CreateProperty] public string Name => m_name;
    [CreateProperty] public Sprite Icon => m_icon;
    [CreateProperty] public GameObject PlacablePrefab => m_placablePrefab;
    [CreateProperty] public GameObject IndicatorPrefab => m_indicatorPrefab;
    [CreateProperty] public string Description => m_description;
    [CreateProperty] public int Amount => m_amount;
}
