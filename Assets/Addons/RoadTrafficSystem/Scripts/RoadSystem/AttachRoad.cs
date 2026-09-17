using System.Collections;
using UnityEngine;

namespace Assets.RoadTrafficSystem.Scripts.RoadSystem
{
    public enum AttachOrientation { Perpendicular, AlongTangent }

    // Snaps this object onto the nearest point of a target RoadCreator and builds a small
    // width-matched mesh piece there (driveway/branch stub, or an end-cap if AlongTangent).
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class AttachRoad : MonoBehaviour
    {
        [Header("Target")]
        public RoadCreator targetRoad;

        [Header("Placement")]
        [Tooltip("Perpendicular = branches off the side (driveway). AlongTangent = extends the road's direction (end-cap).")]
        public AttachOrientation orientation = AttachOrientation.Perpendicular;
        [Tooltip("Extra gap pushed out from the snap point.")]
        public float attachGap = 0f;

        [Header("Piece Shape")]
        public float pieceLength = 6f;
        [Tooltip("Leave at 0 to auto-match targetRoad.width.")]
        public float widthOverride = 0f;
        public bool generateCollider = true;

        [HideInInspector] public Vector3 attachedPoint;
        [HideInInspector] public float matchedWidth = 6f;

        Mesh _mesh;
        MeshFilter _mf;
        MeshCollider _collider;

        void OnEnable()
        {
            _mf = GetComponent<MeshFilter>();
            if (_mesh == null)
            {
                _mesh = new Mesh { name = "AttachRoadMesh_" + GetInstanceID() };
                _mf.sharedMesh = _mesh;
            }
            RegenerateMesh();
        }

        // Positions this object at the nearest point on targetRoad and rebuilds its mesh
        // to match the road's width. Call from the Inspector button, or right-click > this menu item.
        [ContextMenu("Snap To Target Road")]
        public void SnapAndResize()
        {
            if (targetRoad == null) return;

            var path = targetRoad.GetWorldPath();
            if (path.Count < 2) return;

            Vector3 searchPos = transform.position;
            float best = float.MaxValue;
            int bestIndex = 0;

            for (int i = 0; i < path.Count; i++)
            {
                float d = (path[i] - searchPos).sqrMagnitude;
                if (d < best) { best = d; bestIndex = i; }
            }

            Vector3 p = path[bestIndex];
            Vector3 fwd = bestIndex == 0 ? (path[1] - path[0]).normalized
                        : bestIndex == path.Count - 1 ? (path[bestIndex] - path[bestIndex - 1]).normalized
                        : (path[bestIndex + 1] - path[bestIndex - 1]).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;

            matchedWidth = widthOverride > 0f ? widthOverride : targetRoad.width;
            attachedPoint = p;

            Vector3 facing = orientation == AttachOrientation.Perpendicular ? right : fwd;
            Vector3 basePos = orientation == AttachOrientation.Perpendicular
                ? p + right * (targetRoad.width * 0.5f + attachGap)
                : p + fwd * attachGap;

            transform.position = basePos;
            transform.rotation = Quaternion.LookRotation(facing, Vector3.up);

            RegenerateMesh();
        }

        void RegenerateMesh()
        {
            if (_mf == null) _mf = GetComponent<MeshFilter>();
            if (_mesh == null)
            {
                _mesh = new Mesh { name = "AttachRoadMesh_" + GetInstanceID() };
                _mf.sharedMesh = _mesh;
            }

            float halfW = matchedWidth * 0.5f;
            Vector3[] verts =
            {
                new Vector3(-halfW, 0, 0),
                new Vector3(halfW, 0, 0),
                new Vector3(-halfW, 0, pieceLength),
                new Vector3(halfW, 0, pieceLength),
            };
            Vector2[] uvs = { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            int[] tris = { 0, 2, 1, 1, 2, 3 };

            _mesh.Clear();
            _mesh.vertices = verts;
            _mesh.uv = uvs;
            _mesh.triangles = tris;
            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
            _mesh.RecalculateTangents();

            if (generateCollider)
            {
                if (_collider == null) _collider = GetComponent<MeshCollider>();
                if (_collider == null) _collider = gameObject.AddComponent<MeshCollider>();
                _collider.sharedMesh = null;
                _collider.sharedMesh = _mesh;
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(attachedPoint, 0.4f);
            Gizmos.DrawLine(transform.position, attachedPoint);
        }
    }
}