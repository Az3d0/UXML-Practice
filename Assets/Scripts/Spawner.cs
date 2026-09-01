using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject m_prefab;
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawSphere(Vector3.zero, 1);
    }

    public void SpawnPrefab()
    {
        Instantiate(m_prefab, transform.position, Quaternion.identity);
    }
}
