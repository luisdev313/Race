using Assets.RoadTrafficSystem.Scripts.RoadSystem;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Create_Tree
{
    // Scatters trees across an area at Start, then respawns each one at its own spot
    // after a random delay once it's destroyed (chopped down, etc). Skips any spot too
    // close to a RoadCreator path or an AttachRoad piece.
    public class TreeRespawner : MonoBehaviour
    {
        [Header("Spawn Area (footprint centered on this transform)")]
        public Vector2 areaSize = new Vector2(100f, 100f); // x = width, y = depth (world Z)
        public float raycastHeight = 50f;

        [Header("Tree Prefabs")]
        public GameObject[] treePrefabs;

        [Header("Density / Spacing")]
        public int maxTrees = 200;
        public float minSpacing = 4f;
        [Range(1, 100)] public int maxPlacementAttempts = 30;

        [Header("Road Avoidance")]
        public bool avoidRoads = true;
        public float roadBuffer = 2f;

        [Header("Terrain")]
        public LayerMask terrainMask = ~0;
        [Range(0, 89)] public float maxSlope = 40f;

        [Header("Respawn")]
        public float respawnDelayMin = 60f;
        public float respawnDelayMax = 180f;

        readonly List<Vector3> _treePositions = new List<Vector3>();
        AttachRoad[] _attachPieces;

        void Start()
        {
            _attachPieces = FindObjectsByType<AttachRoad>(FindObjectsSortMode.None);
            for (int i = 0; i < maxTrees; i++)
                TrySpawnOne();
        }

        bool TrySpawnOne()
        {
            for (int attempt = 0; attempt < maxPlacementAttempts; attempt++)
            {
                Vector3 candidate = RandomPointInArea();

                if (!TryProjectToTerrain(candidate, out Vector3 grounded, out Vector3 normal))
                    continue;

                if (Vector3.Angle(normal, Vector3.up) > maxSlope)
                    continue;

                if (avoidRoads && IsNearRoad(grounded))
                    continue;

                if (IsTooCloseToOtherTree(grounded))
                    continue;

                SpawnTreeAt(grounded);
                return true;
            }
            return false;
        }

        Vector3 RandomPointInArea()
        {
            Vector3 c = transform.position;
            return new Vector3(
                c.x + Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f),
                c.y + raycastHeight,
                c.z + Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f));
        }

        bool TryProjectToTerrain(Vector3 fromAbove, out Vector3 point, out Vector3 normal)
        {
            Ray ray = new Ray(fromAbove, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, raycastHeight * 2f, terrainMask))
            {
                point = hit.point;
                normal = hit.normal;
                return true;
            }
            point = fromAbove;
            normal = Vector3.up;
            return false;
        }

        bool IsNearRoad(Vector3 worldPos)
        {
            if (RoadNetwork.Instance != null)
            {
                foreach (var road in RoadNetwork.Instance.roads)
                {
                    if (road == null) continue;
                    float clearance = road.width * 0.5f + roadBuffer;
                    if (DistanceToPath(worldPos, road.GetWorldPath()) < clearance)
                        return true;
                }
            }

            if (_attachPieces != null)
            {
                foreach (var attach in _attachPieces)
                {
                    if (attach == null) continue;
                    float clearance = Mathf.Max(attach.matchedWidth, attach.pieceLength) * 0.5f + roadBuffer;
                    if (Vector3.Distance(worldPos, attach.attachedPoint) < clearance)
                        return true;
                }
            }

            return false;
        }

        static float DistanceToPath(Vector3 point, List<Vector3> path)
        {
            if (path.Count == 0) return float.MaxValue;
            if (path.Count == 1) return Vector3.Distance(point, path[0]);

            float best = float.MaxValue;
            for (int i = 0; i < path.Count - 1; i++)
                best = Mathf.Min(best, DistanceToSegment(point, path[i], path[i + 1]));
            return best;
        }

        static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float t = Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 0.0001f);
            t = Mathf.Clamp01(t);
            return Vector3.Distance(p, a + ab * t);
        }

        bool IsTooCloseToOtherTree(Vector3 pos)
        {
            foreach (var p in _treePositions)
                if (Vector3.Distance(p, pos) < minSpacing)
                    return true;
            return false;
        }

        void SpawnTreeAt(Vector3 pos)
        {
            if (treePrefabs == null || treePrefabs.Length == 0) return;

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            GameObject instance = Instantiate(prefab, pos, Quaternion.Euler(0, Random.Range(0f, 360f), 0), transform);

            var marker = instance.AddComponent<TreeMarker>();
            marker.owner = this;
            marker.spawnPosition = pos;

            _treePositions.Add(pos);
        }

        public void ScheduleRespawn(Vector3 vacatedPosition)
        {
            _treePositions.Remove(vacatedPosition);
            StartCoroutine(RespawnAfterDelay(vacatedPosition));
        }

        IEnumerator RespawnAfterDelay(Vector3 position)
        {
            yield return new WaitForSeconds(Random.Range(respawnDelayMin, respawnDelayMax));

            if (avoidRoads && IsNearRoad(position))
                yield break; // a road got built over this spot since — leave it empty

            SpawnTreeAt(position);
        }

        void OnDrawGizmosSelected()
        {
            Vector3 size = new Vector3(areaSize.x, 0.1f, areaSize.y);
            Gizmos.color = new Color(0f, 1f, 0f, 0.25f);
            Gizmos.DrawCube(transform.position, size);
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}