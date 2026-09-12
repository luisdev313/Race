using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.Softbody
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class CutTreeMesh : MonoBehaviour
    {
        [Header("Stump Settings")]
        [SerializeField] private float stumpHeight = 0.8f;
        [SerializeField] private float stumpRadius = 0.4f;
        [SerializeField] private int stumpSegments = 12;

        [Header("Cut Surface")]
        [SerializeField] private bool showRings = true;
        [SerializeField] private int ringCount = 8;

        private void Start()
        {
            CreateCutTree();
        }

        void CreateCutTree()
        {
            Mesh mesh = new Mesh();
            mesh.name = "Cut Tree Stump";

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();
            List<Vector2> uvs = new List<Vector2>();

            // Bottom vertices
            for (int i = 0; i <= stumpSegments; i++)
            {
                float angle = (float)i / stumpSegments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * stumpRadius;
                float z = Mathf.Sin(angle) * stumpRadius;
                verts.Add(new Vector3(x, 0, z));
                uvs.Add(new Vector2((float)i / stumpSegments, 0));
            }

            // Top vertices
            for (int i = 0; i <= stumpSegments; i++)
            {
                float angle = (float)i / stumpSegments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * stumpRadius;
                float z = Mathf.Sin(angle) * stumpRadius;
                verts.Add(new Vector3(x, stumpHeight, z));
                uvs.Add(new Vector2((float)i / stumpSegments, 1));
            }

            // Side triangles
            for (int i = 0; i < stumpSegments; i++)
            {
                int bottom = i;
                int top = i + stumpSegments + 1;

                tris.Add(bottom);
                tris.Add(top);
                tris.Add(bottom + 1);

                tris.Add(bottom + 1);
                tris.Add(top);
                tris.Add(top + 1);
            }

            // Bottom cap
            int bottomCenter = verts.Count;
            verts.Add(new Vector3(0, 0, 0));
            uvs.Add(new Vector2(0.5f, 0.5f));

            for (int i = 0; i < stumpSegments; i++)
            {
                tris.Add(bottomCenter);
                tris.Add(i);
                tris.Add(i + 1);
            }

            // Top cap (cut surface with rings)
            int topCenter = verts.Count;
            verts.Add(new Vector3(0, stumpHeight, 0));
            uvs.Add(new Vector2(0.5f, 0.5f));

            if (showRings)
            {
                // Create tree rings
                for (int ring = 0; ring < ringCount; ring++)
                {
                    float ringRadius = stumpRadius * ((float)(ring + 1) / (ringCount + 1));
                    int ringStart = verts.Count;

                    for (int i = 0; i <= stumpSegments; i++)
                    {
                        float angle = (float)i / stumpSegments * Mathf.PI * 2f;
                        float x = Mathf.Cos(angle) * ringRadius;
                        float z = Mathf.Sin(angle) * ringRadius;
                        verts.Add(new Vector3(x, stumpHeight + 0.001f, z));
                        uvs.Add(new Vector2(0.5f + Mathf.Cos(angle) * 0.5f, 0.5f + Mathf.Sin(angle) * 0.5f));
                    }
                }
            }

            // Top cap triangles
            for (int i = 0; i < stumpSegments; i++)
            {
                tris.Add(topCenter);
                tris.Add(stumpSegments + 1 + i + 1);
                tris.Add(stumpSegments + 1 + i);
            }

            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            GetComponent<MeshFilter>().mesh = mesh;
        }
    }
}