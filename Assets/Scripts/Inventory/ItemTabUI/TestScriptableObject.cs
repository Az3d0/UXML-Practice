using UnityEngine;

[CreateAssetMenu(fileName = "TestScriptableObject", menuName = "Scriptable Objects/TestScriptableObject")]
public class TestScriptableObject : ScriptableObject
{
    private string m_nameID = "test";
    public string NameID => m_nameID;
}
