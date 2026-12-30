using UnityEngine;

public class MagneticObjectSpawner : MonoBehaviour
{
    private Vector2 m_normalStartingDirection;

    [SerializeField] private GameObject m_prefab;
    [SerializeField] private GameObject m_target;
    [SerializeField] private float m_speed;
    [SerializeField] private float m_rateOfSpawn;
    [SerializeField] [Range(0,360)] private float m_spreadAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LerpAlongBezierCurve()
    {

    }
}

public class BezierCurve
{
    private Vector2 p0;
    private Vector2 p1;
    private Vector2 p2;
    private Vector2 p3;
    private float m_symmetryParam;

    BezierCurve(Vector2 origin, Vector2 direction, Vector2 end, float symmetryParam)
    {
        p0 = origin;
        p1 = direction;
        p3 = end;
        p2 = calculateP2(symmetryParam);
        m_symmetryParam = symmetryParam;
    }
    BezierCurve(Vector2 origin, Vector2 departureDirection, Vector2 arrivalDirection, Vector2 end)
    {
        p0 = origin;
        p1 = departureDirection;
        p2 = arrivalDirection;
        p3 = end;
    }
    Vector2 calculateP2(float symmetryParam)
    {

        //find using line reflection matrix
        return new Vector2(0, 0);
    }

    public Vector2 LerpPosition(float t)
    {
        Vector2 P = p0 + t * (-3 * p0 + 3 * p1) + Mathf.Pow(t, 2) * (3 * p0 - 6 * p1 + 3 * p2) + Mathf.Pow(t, 3) * (-p0 + 3 * p1 - 3 * p2 + p3);
        return P;
    }
}