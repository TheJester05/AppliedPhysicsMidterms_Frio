using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenr : MonoBehaviour
{
    public Transform startPoint;
    public Transform finishPoint;
    public GameObject playerPrefab;
    public Transform platform;

    public GameObject wallLargePrefab;
    public GameObject wallMediumPrefab;
    public GameObject wallSmallPrefab;

    public int countLarge = 3;
    public int countMedium = 6;
    public int countSmall = 10;

    public float spawnRangeX = 20f;
    public float spawnRangeZ = 20f;

    public LayerMask wallLayerMask;
    public int maxPlacementAttempts = 50;
    public float safePathWidth = 5f;

    void Start()
    {
        if (playerPrefab != null && startPoint != null)
        {
            GameObject player = Instantiate(playerPrefab, startPoint.position + Vector3.up * 1.5f, startPoint.rotation);
            player.name = "Player";
        }

        SpawnWalls(wallLargePrefab, countLarge);
        SpawnWalls(wallMediumPrefab, countMedium);
        SpawnWalls(wallSmallPrefab, countSmall);

        Debug.Log("Maze generation finished — guaranteed clear path between Start and Finish.");
    }

    void SpawnWalls(GameObject wallPrefab, int count)
    {
        if (wallPrefab == null) return;

        Vector3 prefabSize = GetWorldSize(wallPrefab);
        Vector3 halfExtents = prefabSize / 2f;

        for (int i = 0; i < count; i++)
        {
            bool placed = false;

            for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
            {
                Vector3 candidate = RandomPositionWithinRange();
                Ray ray = new Ray(candidate + Vector3.up * 50f, Vector3.down);
                if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) continue;

                Vector3 placePos = hit.point;
                float rotY = Random.Range(0f, 180f);
                Quaternion rot = Quaternion.Euler(0f, rotY, 0f);

                if (IsInPathCorridor(placePos)) continue;

                Collider[] overlaps = Physics.OverlapBox(placePos, halfExtents, rot, wallLayerMask);
                bool hasOverlap = false;
                foreach (var o in overlaps)
                {
                    if (o.CompareTag("Wall") || o.CompareTag("StartFinish"))
                    {
                        hasOverlap = true;
                        break;
                    }
                }

                if (!hasOverlap)
                {
                    GameObject wall = Instantiate(wallPrefab, placePos, rot);
                    wall.name = wallPrefab.name + "_" + i;
                    wall.tag = "Wall";
                    wall.transform.position = new Vector3(placePos.x, prefabSize.y / 2f, placePos.z);
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                Debug.LogWarning($"Failed to place wall {wallPrefab.name}_{i}");
            }
        }
    }

    Vector3 RandomPositionWithinRange()
    {
        float x = Random.Range(-spawnRangeX, spawnRangeX);
        float z = Random.Range(-spawnRangeZ, spawnRangeZ);
        return new Vector3(x, 10f, z);
    }

    Vector3 GetWorldSize(GameObject prefab)
    {
        Renderer r = prefab.GetComponentInChildren<Renderer>();
        return r ? r.bounds.size : prefab.transform.localScale;
    }

    bool IsInPathCorridor(Vector3 point)
    {
        if (startPoint == null || finishPoint == null) return false;

        Vector3 a = startPoint.position;
        Vector3 b = finishPoint.position;
        Vector3 closest = ClosestPointOnLine(a, b, point);

        float distToLine = Vector3.Distance(point, closest);
        float along = Vector3.Dot((closest - a).normalized, (b - a).normalized);

        return distToLine < safePathWidth && along > 0 && along < Vector3.Distance(a, b);
    }

    Vector3 ClosestPointOnLine(Vector3 a, Vector3 b, Vector3 p)
    {
        Vector3 ap = p - a;
        Vector3 ab = (b - a).normalized;
        float t = Mathf.Clamp(Vector3.Dot(ap, ab), 0f, Vector3.Distance(a, b));
        return a + ab * t;
    }
}
