using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.RoadTrafficSystem.Scripts.RoadSystem
{
    // Records that this road's start/end point is welded to a point on another RoadCreator.
    [System.Serializable]
    public class RoadConnection
    {
        public RoadCreator connectedRoad;
        public int connectedPointIndex = -1;
        public bool IsConnected => connectedRoad != null;
    }

    // Spline-based road mesh generator. Add points (via RoadEditor's Draw Mode, or by
    // editing the list directly) and it builds a smoothed ribbon mesh + collider.
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class RoadCreator : MonoBehaviour
    {
        [Header("Path (local space control points)")]
        public List<Vector3> points = new List<Vector3>();

        [Header("Shape")]
        public float width = 6f;
        [Range(1, 12)] public int resolutionPerSegment = 8;
        public float textureTileLength = 4f;
        public bool flipFaces = false;

        [Header("Terrain")]
        public bool snapToTerrain = true;
        public LayerMask terrainMask = ~0;
        public float heightOffset = 0.05f;

        [Header("Collision")]
        public bool generateCollider = true;

        [Header("Connections (set automatically by Draw Mode)")]
        public RoadConnection startConnection = new RoadConnection();
        public RoadConnection endConnection = new RoadConnection();

        Mesh _mesh;
        MeshFilter _mf;
        MeshCollider _collider;

        void OnEnable()
        {
            _mf = GetComponent<MeshFilter>();
            RegenerateMesh();

            if (gameObject.scene.IsValid())
                RoadNetwork.GetOrCreate().Register(this);
        }

        void OnDisable()
        {
            if (RoadNetwork.Instance != null)
                RoadNetwork.Instance.Unregister(this);
        }

        void OnValidate()
        {
            RegenerateMesh();
        }

        // Smoothed world-space path, exposed so other scripts (e.g. AttachRoad) can query it.
        public List<Vector3> GetWorldPath() => BuildSmoothPath();

        public void RegenerateMesh()
        {
            if (points.Count < 2) return;

            if (_mf == null) _mf = GetComponent<MeshFilter>();
            if (_mesh == null)
            {
                _mesh = new Mesh { name = "RoadMesh_" + GetInstanceID() };
                _mf.sharedMesh = _mesh;
            }

            List<Vector3> path = BuildSmoothPath();
            if (path.Count < 2) return;

            var verts = new List<Vector3>(path.Count * 2);
            var uvs = new List<Vector2>(path.Count * 2);
            var tris = new List<int>((path.Count - 1) * 6);

            float distanceAccum = 0f;

            for (int i = 0; i < path.Count; i++)
            {
                Vector3 fwd = i == 0 ? (path[1] - path[0]).normalized
                            : i == path.Count - 1 ? (path[i] - path[i - 1]).normalized
                            : (path[i + 1] - path[i - 1]).normalized;

                Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
                Vector3 center = snapToTerrain ? SampleTerrainHeight(path[i]) : path[i];

                if (i > 0) distanceAccum += Vector3.Distance(path[i], path[i - 1]);
                float v = distanceAccum / Mathf.Max(textureTileLength, 0.01f);

                Vector3 left = center - right * (width * 0.5f);
                Vector3 rightV = center + right * (width * 0.5f);

                verts.Add(transform.InverseTransformPoint(left));
                verts.Add(transform.InverseTransformPoint(rightV));
                uvs.Add(new Vector2(0f, v));
                uvs.Add(new Vector2(1f, v));

                if (i > 0)
                {
                    int b = (i - 1) * 2;
                    if (!flipFaces)
                    {
                        tris.Add(b); tris.Add(b + 2); tris.Add(b + 1);
                        tris.Add(b + 1); tris.Add(b + 2); tris.Add(b + 3);
                    }
                    else
                    {
                        tris.Add(b + 1); tris.Add(b + 2); tris.Add(b);
                        tris.Add(b + 3); tris.Add(b + 2); tris.Add(b + 1);
                    }
                }
            }

            _mesh.Clear();
            _mesh.SetVertices(verts);
            _mesh.SetUVs(0, uvs);
            _mesh.SetTriangles(tris, 0);
            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
            _mesh.RecalculateTangents();

            if (generateCollider)
            {
                if (_collider == null) _collider = GetComponent<MeshCollider>();
                if (_collider == null) _collider = gameObject.AddComponent<MeshCollider>();
                // Reassigning forces the collider to pick up the in-place mesh edit.
                _collider.sharedMesh = null;
                _collider.sharedMesh = _mesh;
            }
        }

        Vector3 SampleTerrainHeight(Vector3 worldPos)
        {
            Ray ray = new Ray(worldPos + Vector3.up * 500f, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, 2000f, terrainMask))
                return hit.point + Vector3.up * heightOffset;
            return worldPos;
        }

        List<Vector3> BuildSmoothPath()
        {
            var world = new List<Vector3>(points.Count);
            foreach (var p in points) world.Add(transform.TransformPoint(p));

            if (world.Count < 3 || resolutionPerSegment <= 1)
                return world;

            var smooth = new List<Vector3>();
            for (int i = 0; i < world.Count - 1; i++)
            {
                Vector3 p0 = world[Mathf.Max(i - 1, 0)];
                Vector3 p1 = world[i];
                Vector3 p2 = world[i + 1];
                Vector3 p3 = world[Mathf.Min(i + 2, world.Count - 1)];

                for (int s = 0; s < resolutionPerSegment; s++)
                    smooth.Add(CatmullRom(p0, p1, p2, p3, s / (float)resolutionPerSegment));
            }
            smooth.Add(world[world.Count - 1]);
            return smooth;
        }

        static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t, t3 = t2 * t;
            return 0.5f * (2f * p1 + (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        void OnDrawGizmosSelected()
        {
            if (points == null) return;
            Gizmos.color = Color.yellow;
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 wp = transform.TransformPoint(points[i]);
                Gizmos.DrawSphere(wp, 0.3f);
                if (i > 0) Gizmos.DrawLine(transform.TransformPoint(points[i - 1]), wp);
            }
        }
    }
}