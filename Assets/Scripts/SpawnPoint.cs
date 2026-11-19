using UnityEngine;
using UnityEngine.AI;

public static class SpawnPoint
{
    public static Vector3 FarFrom(Vector3 home, Vector3[] avoid, float minDistance)
    {
        for (int i = 0; i < 50; i++)
        {
            Vector3 spot = RandomNavMeshPoint();
            if (spot == Vector3.zero)
                return home;

            float closest = float.MaxValue;
            foreach (Vector3 point in avoid)
                closest = Mathf.Min(closest, Vector3.Distance(spot, point));

            if (closest >= minDistance)
                return spot;
        }
        return home;
    }

    static Vector3 RandomNavMeshPoint()
    {
        NavMeshTriangulation map = NavMesh.CalculateTriangulation();
        if (map.indices.Length == 0)
            return Vector3.zero;

        int t = Random.Range(0, map.indices.Length / 3) * 3;
        Vector3 point = (map.vertices[map.indices[t]]
            + map.vertices[map.indices[t + 1]]
            + map.vertices[map.indices[t + 2]]) / 3f;

        if (NavMesh.SamplePosition(point, out NavMeshHit hit, 20f, NavMesh.AllAreas))
            return hit.position;
        return point;
    }
}
