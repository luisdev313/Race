using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.Softbody
{
    public class DynamicGrass : MonoBehaviour
    {
        [Header("Grass Generation")]
        [SerializeField] private int grassResolution = 20;
        [SerializeField] private float grassSize = 10f;
        [SerializeField] private float grassHeight = 0.5f;
        [SerializeField] private float grassWidth = 0.1f;

        [Header("Wind Settings")]
        [SerializeField] private float windStrength = 0.3f;
        [SerializeField] private float windSpeed = 1f;
        [SerializeField] private float windScale = 0.5f;

        [Header("Interaction")]
        [SerializeField] private float interactionRadius = 1f;
        [SerializeField] private float interactionStrength = 0.5f;
        [SerializeField] private float recoverySpeed = 2f;
        [SerializeField] public LayerMask interactionLayers;

        [Header("Mesh Reference")]
        public GameObject meshOrigine;

        private Mesh grassMesh;
        private Vector3[] originalVertices;
        private Vector3[] displacedVertices;
        private List<Vector3> interactionPoints = new List<Vector3>();
        private List<float> interactionStrengths = new List<float>();

        void Start()
        {
            if (meshOrigine != null)
            {
                MeshFilter mf = meshOrigine.GetComponent<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    grassMesh = Instantiate(mf.sharedMesh);
                    originalVertices = grassMesh.vertices;
                    displacedVertices = new Vector3[originalVertices.Length];
                    System.Array.Copy(originalVertices, displacedVertices, originalVertices.Length);
                    GetComponent<MeshFilter>().mesh = grassMesh;
                }
                else
                {
                    GenerateGrassMesh();
                }
            }
            else
            {
                GenerateGrassMesh();
            }
        }

        void Update()
        {
            UpdateWindAnimation();
            UpdateInteractions();
            ApplyVertexDisplacement();
        }

        void GenerateGrassMesh()
        {
            grassMesh = new Mesh();
            grassMesh.name = "Dynamic Grass";

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uvs = new List<Vector2>();
            List<Color> colors = new List<Color>();

            float stepSize = grassSize / grassResolution;

            for (int x = 0; x < grassResolution; x++)
            {
                for (int z = 0; z < grassResolution; z++)
                {
                    Vector3 basePos = new Vector3(
                        x * stepSize - grassSize / 2f,
                        0,
                        z * stepSize - grassSize / 2f
                    );

                    // Add randomness to position
                    basePos.x += Random.Range(-stepSize * 0.3f, stepSize * 0.3f);
                    basePos.z += Random.Range(-stepSize * 0.3f, stepSize * 0.3f);

                    float heightVariation = Random.Range(0.7f, 1f);
                    CreateGrassBlade(vertices, triangles, uvs, colors, basePos, heightVariation);
                }
            }

            grassMesh.SetVertices(vertices);
            grassMesh.SetTriangles(triangles, 0);
            grassMesh.SetUVs(0, uvs);
            grassMesh.SetColors(colors);
            grassMesh.RecalculateNormals();

            originalVertices = grassMesh.vertices;
            displacedVertices = new Vector3[originalVertices.Length];
            System.Array.Copy(originalVertices, displacedVertices, originalVertices.Length);

            GetComponent<MeshFilter>().mesh = grassMesh;
        }

        void CreateGrassBlade(List<Vector3> vertices, List<int> triangles, List<Vector2> uvs, List<Color> colors, Vector3 basePos, float heightVar)
        {
            int vertexIndex = vertices.Count;
            float height = grassHeight * heightVar;
            float width = grassWidth * Random.Range(0.8f, 1.2f);

            // Create grass blade (quad with 2 triangles)
            Vector3 right = Vector3.right * width * 0.5f;

            // Bottom vertices
            vertices.Add(basePos - right);
            vertices.Add(basePos + right);

            // Top vertices
            vertices.Add(basePos - right * 0.2f + Vector3.up * height);
            vertices.Add(basePos + right * 0.2f + Vector3.up * height);

            // Triangles
            triangles.Add(vertexIndex);
            triangles.Add(vertexIndex + 2);
            triangles.Add(vertexIndex + 1);

            triangles.Add(vertexIndex + 1);
            triangles.Add(vertexIndex + 2);
            triangles.Add(vertexIndex + 3);

            // UVs
            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(0, 1));
            uvs.Add(new Vector2(1, 1));

            // Colors (store height in color for vertex shader use)
            colors.Add(new Color(0, 0, 0, 0)); // Base
            colors.Add(new Color(0, 0, 0, 0)); // Base
            colors.Add(new Color(1, 1, 1, 1)); // Top
            colors.Add(new Color(1, 1, 1, 1)); // Top
        }

        void UpdateWindAnimation()
        {
            float time = Time.time * windSpeed;

            for (int i = 0; i < originalVertices.Length; i++)
            {
                Vector3 worldPos = transform.TransformPoint(originalVertices[i]);

                float windX = Mathf.PerlinNoise(worldPos.x * windScale + time, worldPos.z * windScale) * 2f - 1f;
                float windZ = Mathf.PerlinNoise(worldPos.x * windScale - time, worldPos.z * windScale + time) * 2f - 1f;

                // Apply wind only to top vertices (based on Y position)
                float heightFactor = originalVertices[i].y / grassHeight;
                heightFactor = Mathf.Clamp01(heightFactor);

                Vector3 windDisplacement = new Vector3(windX, 0, windZ) * windStrength * heightFactor;
                displacedVertices[i] = originalVertices[i] + windDisplacement;
            }
        }

        void UpdateInteractions()
        {
            // Decay existing interactions
            for (int i = interactionStrengths.Count - 1; i >= 0; i--)
            {
                interactionStrengths[i] -= recoverySpeed * Time.deltaTime;
                if (interactionStrengths[i] <= 0)
                {
                    interactionPoints.RemoveAt(i);
                    interactionStrengths.RemoveAt(i);
                }
            }

            // Find nearby objects
            Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, grassSize * 0.5f + interactionRadius, interactionLayers);

            foreach (Collider col in nearbyObjects)
            {
                Vector3 interactionPos = col.ClosestPoint(transform.position);
                AddInteraction(interactionPos);
            }
        }

        public void AddInteraction(Vector3 worldPosition)
        {
            Vector3 localPos = transform.InverseTransformPoint(worldPosition);

            // Check if interaction already exists nearby
            bool foundExisting = false;
            for (int i = 0; i < interactionPoints.Count; i++)
            {
                if (Vector3.Distance(interactionPoints[i], localPos) < interactionRadius * 0.5f)
                {
                    interactionStrengths[i] = interactionStrength;
                    foundExisting = true;
                    break;
                }
            }

            if (!foundExisting)
            {
                interactionPoints.Add(localPos);
                interactionStrengths.Add(interactionStrength);
            }
        }

        void ApplyVertexDisplacement()
        {
            for (int i = 0; i < displacedVertices.Length; i++)
            {
                Vector3 vertex = displacedVertices[i];

                // Apply interactions
                foreach (var point in interactionPoints)
                {
                    float distance = Vector3.Distance(new Vector3(vertex.x, 0, vertex.z), new Vector3(point.x, 0, point.z));

                    if (distance < interactionRadius)
                    {
                        float influence = 1f - (distance / interactionRadius);
                        influence = Mathf.Pow(influence, 2);

                        Vector3 direction = vertex - point;
                        direction.y = 0;
                        direction.Normalize();

                        float heightFactor = originalVertices[i].y / grassHeight;
                        heightFactor = Mathf.Clamp01(heightFactor);

                        int pointIndex = interactionPoints.IndexOf(point);
                        float strength = interactionStrengths[pointIndex];

                        vertex += direction * influence * strength * heightFactor;
                        vertex.y -= influence * strength * heightFactor * 0.3f; // Bend down
                    }
                }

                displacedVertices[i] = vertex;
            }

            grassMesh.vertices = displacedVertices;
            grassMesh.RecalculateNormals();
        }

        void OnDrawGizmosSelected()
        {
            // Draw interaction radius
            Gizmos.color = Color.yellow;
            foreach (var point in interactionPoints)
            {
                Vector3 worldPos = transform.TransformPoint(point);
                Gizmos.DrawWireSphere(worldPos, interactionRadius);
            }

            // Draw grass area
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, new Vector3(grassSize, 0.1f, grassSize));
        }
    }
}