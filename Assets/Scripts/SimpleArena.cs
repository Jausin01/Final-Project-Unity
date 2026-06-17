using UnityEngine;

public class SimpleArena : MonoBehaviour
{
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private float radius = 12f;
    [SerializeField] private int wallCount = 64;

    public void Create(Vector3 center, float radiusOverride, int wallCountOverride)
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        float radius = radiusOverride;
        int wallCount = wallCountOverride;

        for (int i = 0; i < wallCount; i++)
        {
            float angle = i * Mathf.PI * 2f / wallCount;

            Vector3 direction = new Vector3(
                Mathf.Cos(angle),
                0,
                Mathf.Sin(angle)
            );

            Vector3 pos = center + direction * radius;

            GameObject wall = Instantiate(wallPrefab, pos, Quaternion.identity, transform);

            wall.transform.LookAt(center);
        }
    }

    public void DestroyArena()
    {
        Destroy(gameObject);
    }

    public void SetWallPrefab(GameObject prefab)
    {
        wallPrefab = prefab;
    }
}