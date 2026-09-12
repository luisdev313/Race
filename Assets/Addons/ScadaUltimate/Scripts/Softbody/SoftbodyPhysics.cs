using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.Softbody
{
    [RequireComponent(typeof(MeshFilter))]
    public class SoftbodyPhysics : MonoBehaviour
    {
        [Header("Physics Settings")]
        [SerializeField] private float springStiffness = 50f;
        [SerializeField] private float damping = 5f;
        [SerializeField] private float mass = 1f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Structure")]
        [SerializeField] private float maxSpringLength = 0.5f;
        [SerializeField] private bool useStructuralSprings = true;
        [SerializeField] private bool useShearSprings = true;
        [SerializeField] private bool useBendSprings = false;

        [Header("Collision")]
        [SerializeField] private float collisionRadius = 0.1f;
        [SerializeField] private LayerMask collisionLayer = -1;

        private class Particle
        {
            public Vector3 position;
            public Vector3 velocity;
            public Vector3 force;
            public bool isFixed;

            public Particle(Vector3 pos)
            {
                position = pos;
                velocity = Vector3.zero;
                force = Vector3.zero;
                isFixed = false;
            }
        }

        private class Spring
        {
            public int particleA;
            public int particleB;
            public float restLength;

            public Spring(int a, int b, float length)
            {
                particleA = a;
                particleB = b;
                restLength = length;
            }
        }

        private Mesh mesh;
        private Vector3[] originalVertices;
        private Particle[] particles;
        private List<Spring> springs;
        private int[] triangles;

        void Start()
        {
            InitializeSoftbody();
        }

        void InitializeSoftbody()
        {
            mesh = GetComponent<MeshFilter>().mesh;
            originalVertices = mesh.vertices;
            triangles = mesh.triangles;

            // Create particles from vertices
            particles = new Particle[originalVertices.Length];
            for (int i = 0; i < originalVertices.Length; i++)
            {
                particles[i] = new Particle(transform.TransformPoint(originalVertices[i]));
            }

            // Create springs
            springs = new List<Spring>();
            HashSet<(int, int)> existingConnections = new HashSet<(int, int)>();

            // Structural springs (edges of triangles)
            if (useStructuralSprings)
            {
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    AddSpring(triangles[i], triangles[i + 1], existingConnections);
                    AddSpring(triangles[i + 1], triangles[i + 2], existingConnections);
                    AddSpring(triangles[i + 2], triangles[i], existingConnections);
                }
            }

            // Shear springs (diagonal connections)
            if (useShearSprings)
            {
                for (int i = 0; i < triangles.Length; i += 3)
                {
                    // Find adjacent triangles and create diagonal springs
                    CreateShearSprings(triangles[i], triangles[i + 1], triangles[i + 2], existingConnections);
                }
            }

            // Bend springs (skip-one connections for stiffness)
            if (useBendSprings)
            {
                CreateBendSprings(existingConnections);
            }
        }

        void AddSpring(int a, int b, HashSet<(int, int)> existing)
        {
            if (a == b) return;

            int min = Mathf.Min(a, b);
            int max = Mathf.Max(a, b);

            if (existing.Contains((min, max))) return;

            float distance = Vector3.Distance(particles[a].position, particles[b].position);
            if (distance <= maxSpringLength)
            {
                springs.Add(new Spring(a, b, distance));
                existing.Add((min, max));
            }
        }

        void CreateShearSprings(int v1, int v2, int v3, HashSet<(int, int)> existing)
        {
            // Add springs between non-adjacent vertices through neighbors
            for (int i = 0; i < triangles.Length; i += 3)
            {
                if (i / 3 == (v1 / 3)) continue; // Skip same triangle

                if (triangles[i] == v1 || triangles[i + 1] == v1 || triangles[i + 2] == v1)
                {
                    if (triangles[i] != v2 && triangles[i] != v3)
                        AddSpring(v1, triangles[i], existing);
                    if (triangles[i + 1] != v2 && triangles[i + 1] != v3)
                        AddSpring(v1, triangles[i + 1], existing);
                    if (triangles[i + 2] != v2 && triangles[i + 2] != v3)
                        AddSpring(v1, triangles[i + 2], existing);
                }
            }
        }

        void CreateBendSprings(HashSet<(int, int)> existing)
        {
            // Create springs between vertices that share a common neighbor
            Dictionary<int, List<int>> connections = new Dictionary<int, List<int>>();

            foreach (var spring in springs)
            {
                if (!connections.ContainsKey(spring.particleA))
                    connections[spring.particleA] = new List<int>();
                if (!connections.ContainsKey(spring.particleB))
                    connections[spring.particleB] = new List<int>();

                connections[spring.particleA].Add(spring.particleB);
                connections[spring.particleB].Add(spring.particleA);
            }

            foreach (var kvp in connections)
            {
                var neighbors = kvp.Value;
                for (int i = 0; i < neighbors.Count; i++)
                {
                    for (int j = i + 1; j < neighbors.Count; j++)
                    {
                        AddSpring(neighbors[i], neighbors[j], existing);
                    }
                }
            }
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            // Reset forces
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].force = Vector3.zero;
                if (!particles[i].isFixed)
                {
                    particles[i].force += Vector3.up * gravity * mass;
                }
            }

            // Apply spring forces
            foreach (var spring in springs)
            {
                Particle pA = particles[spring.particleA];
                Particle pB = particles[spring.particleB];

                Vector3 delta = pB.position - pA.position;
                float distance = delta.magnitude;

                if (distance < 0.0001f) continue;

                Vector3 direction = delta / distance;
                float stretch = distance - spring.restLength;

                Vector3 springForce = direction * stretch * springStiffness;
                Vector3 dampingForce = (pB.velocity - pA.velocity) * damping;
                Vector3 totalForce = springForce + dampingForce;

                if (!pA.isFixed) pA.force += totalForce;
                if (!pB.isFixed) pB.force -= totalForce;
            }

            // Integrate
            for (int i = 0; i < particles.Length; i++)
            {
                if (particles[i].isFixed) continue;

                particles[i].velocity += particles[i].force / mass * dt;
                particles[i].position += particles[i].velocity * dt;

                // Simple collision with ground plane
                HandleCollisions(particles[i]);
            }

            // Update mesh
            Vector3[] vertices = new Vector3[particles.Length];
            for (int i = 0; i < particles.Length; i++)
            {
                vertices[i] = transform.InverseTransformPoint(particles[i].position);
            }

            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        void HandleCollisions(Particle p)
        {
            // Ground collision
            if (p.position.y < collisionRadius)
            {
                p.position.y = collisionRadius;
                p.velocity.y = Mathf.Max(0, p.velocity.y) * 0.5f;
                p.velocity.x *= 0.95f;
                p.velocity.z *= 0.95f;
            }

            // Sphere collision check
            Collider[] colliders = Physics.OverlapSphere(p.position, collisionRadius, collisionLayer);
            foreach (var col in colliders)
            {
                if (col.transform == transform) continue;

                Vector3 closest = col.ClosestPoint(p.position);
                Vector3 delta = p.position - closest;
                float distance = delta.magnitude;

                if (distance < collisionRadius && distance > 0.0001f)
                {
                    Vector3 normal = delta / distance;
                    p.position = closest + normal * collisionRadius;

                    float velDot = Vector3.Dot(p.velocity, normal);
                    if (velDot < 0)
                    {
                        p.velocity -= normal * velDot * 1.5f;
                    }
                }
            }
        }

        public void SetParticleFixed(int index, bool isFixed)
        {
            if (index >= 0 && index < particles.Length)
            {
                particles[index].isFixed = isFixed;
            }
        }

        public void ApplyForceToParticle(int index, Vector3 force)
        {
            if (index >= 0 && index < particles.Length && !particles[index].isFixed)
            {
                particles[index].force += force;
            }
        }

        public void ApplyForceAtPosition(Vector3 worldPosition, Vector3 force, float radius)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                if (particles[i].isFixed) continue;

                float distance = Vector3.Distance(particles[i].position, worldPosition);
                if (distance < radius)
                {
                    float falloff = 1f - (distance / radius);
                    particles[i].force += force * falloff;
                }
            }
        }

        void OnDrawGizmos()
        {
            if (particles == null || springs == null) return;

            Gizmos.color = Color.yellow;
            foreach (var spring in springs)
            {
                Gizmos.DrawLine(particles[spring.particleA].position,
                              particles[spring.particleB].position);
            }

            Gizmos.color = Color.red;
            foreach (var particle in particles)
            {
                if (particle.isFixed)
                    Gizmos.DrawSphere(particle.position, collisionRadius * 1.5f);
            }
        }
    }
}