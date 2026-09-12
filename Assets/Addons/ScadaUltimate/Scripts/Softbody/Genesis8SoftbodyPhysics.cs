using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.Softbody
{
    public class Genesis8SoftbodyPhysics : MonoBehaviour
    {

        [Header("Character Setup")]
        [Tooltip("Root bone of the Genesis 8 character")]
        public Transform characterRoot;

        [Header("Softbody Regions")]
        public bool enableBreastPhysics = true;
        public bool enableButtPhysics = true;
        public bool enableBellyPhysics = true;

        [Header("Butt Physics Settings")]
        [Range(0f, 2f)]
        public float buttJiggleIntensity = 1f;

        [Range(0f, 100f)]
        public float buttStiffness = 30f;

        [Range(0f, 1f)]
        public float buttDamping = 0.6f;

        [Range(0f, 0.2f)]
        public float buttCollisionRadius = 0.08f;

        [Header("Physics Parameters")]
        [Range(0.1f, 10f)]
        public float mass = 1f;

        [Range(0f, 1f)]
        public float damping = 0.5f;

        [Range(0f, 100f)]
        public float springStiffness = 50f;

        [Range(0f, 1f)]
        public float gravity = 0.3f;

        [Range(0f, 1f)]
        public float collisionRadius = 0.05f;

        [Header("Movement Response")]
        [Range(0f, 2f)]
        public float movementInfluence = 1f;

        [Range(0f, 1f)]
        public float rotationInfluence = 0.5f;

        [Header("Advanced Settings")]
        public int substeps = 3;
        public LayerMask collisionLayers = -1;

        // Softbody regions
        private List<SoftbodyNode> nodes = new List<SoftbodyNode>();

        // Common Genesis 8 bone names
        private readonly string[] breastBones = {
        "lPectoral", "rPectoral",
        "lBreast1", "lBreast2", "rBreast1", "rBreast2"
    };

        private readonly string[] buttBones = {
        "lGlute", "rGlute",
        "lButtock", "rButtock",
        "lThighBend", "rThighBend",
        "pelvis"
    };

        private readonly string[] bellyBones = {
        "abdomenLower", "abdomenUpper"
    };

        private Vector3 lastPosition;
        private Quaternion lastRotation;
        private Vector3 velocity;

        private class SoftbodyNode
        {
            public Transform bone;
            public Vector3 currentPos;
            public Vector3 previousPos;
            public Vector3 restPos;
            public Quaternion restRot;
            public float radius;
            public Vector3 force;
            public NodeType type;

            public SoftbodyNode(Transform t, float r, NodeType nodeType)
            {
                bone = t;
                radius = r;
                type = nodeType;
                restPos = t.localPosition;
                restRot = t.localRotation;
                currentPos = t.position;
                previousPos = currentPos;
            }
        }

        private enum NodeType
        {
            Breast,
            Butt,
            Belly
        }

        void Start()
        {
            if (characterRoot == null)
                characterRoot = transform;

            InitializeSoftbody();
            lastPosition = transform.position;
            lastRotation = transform.rotation;
        }

        void InitializeSoftbody()
        {
            nodes.Clear();

            if (enableBreastPhysics)
                AddBonesAsNodes(breastBones, NodeType.Breast);

            if (enableButtPhysics)
                AddBonesAsNodes(buttBones, NodeType.Butt);

            if (enableBellyPhysics)
                AddBonesAsNodes(bellyBones, NodeType.Belly);

            Debug.Log($"Initialized {nodes.Count} softbody nodes for Genesis 8 character");
        }

        void AddBonesAsNodes(string[] boneNames, NodeType type)
        {
            float radius = type == NodeType.Butt ? buttCollisionRadius : collisionRadius;

            foreach (string boneName in boneNames)
            {
                Transform bone = FindBoneRecursive(characterRoot, boneName);
                if (bone != null)
                {
                    nodes.Add(new SoftbodyNode(bone, radius, type));
                }
            }
        }

        Transform FindBoneRecursive(Transform parent, string name)
        {
            if (parent.name.Contains(name))
                return parent;

            foreach (Transform child in parent)
            {
                Transform result = FindBoneRecursive(child, name);
                if (result != null)
                    return result;
            }

            return null;
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime / substeps;

            for (int i = 0; i < substeps; i++)
            {
                UpdateVelocity();
                ApplyForces(dt);
                SolveConstraints(dt);
                UpdateBones();
            }
        }

        void UpdateVelocity()
        {
            Vector3 currentPos = transform.position;
            Quaternion currentRot = transform.rotation;

            velocity = (currentPos - lastPosition) / Time.fixedDeltaTime;

            // Angular velocity influence
            Quaternion deltaRot = currentRot * Quaternion.Inverse(lastRotation);
            deltaRot.ToAngleAxis(out float angle, out Vector3 axis);
            Vector3 angularVel = axis * angle * Mathf.Deg2Rad / Time.fixedDeltaTime;

            foreach (var node in nodes)
            {
                Vector3 offset = node.bone.position - currentPos;
                Vector3 tangentialVel = Vector3.Cross(angularVel, offset);

                // Apply extra jiggle to butt based on movement
                float jiggleMultiplier = node.type == NodeType.Butt ? buttJiggleIntensity : 1f;

                node.force += (velocity * movementInfluence + tangentialVel * rotationInfluence) * jiggleMultiplier / mass;
            }

            lastPosition = currentPos;
            lastRotation = currentRot;
        }

        void ApplyForces(float dt)
        {
            Vector3 gravityForce = Physics.gravity * gravity;

            foreach (var node in nodes)
            {
                // Gravity
                node.force += gravityForce;

                // Verlet integration
                Vector3 temp = node.currentPos;
                Vector3 acceleration = node.force / mass;

                node.currentPos = node.currentPos +
                                (node.currentPos - node.previousPos) * (1f - damping) +
                                acceleration * dt * dt;

                node.previousPos = temp;
                node.force = Vector3.zero;

                // Collision detection
                if (Physics.CheckSphere(node.currentPos, node.radius, collisionLayers))
                {
                    RaycastHit hit;
                    Vector3 dir = node.currentPos - node.previousPos;

                    if (Physics.SphereCast(node.previousPos, node.radius, dir.normalized,
                        out hit, dir.magnitude, collisionLayers))
                    {
                        node.currentPos = hit.point + hit.normal * node.radius;
                        node.previousPos = node.currentPos;
                    }
                }
            }
        }

        void SolveConstraints(float dt)
        {
            foreach (var node in nodes)
            {
                // Spring constraint to rest position
                Vector3 worldRestPos = node.bone.parent.TransformPoint(node.restPos);
                Vector3 delta = worldRestPos - node.currentPos;
                Vector3 springForce = delta * springStiffness * dt;

                node.currentPos += springForce;
            }
        }

        void UpdateBones()
        {
            foreach (var node in nodes)
            {
                if (node.bone != null && node.bone.parent != null)
                {
                    // Convert world position back to local space
                    Vector3 localPos = node.bone.parent.InverseTransformPoint(node.currentPos);

                    // Smooth transition
                    node.bone.localPosition = Vector3.Lerp(
                        node.bone.localPosition,
                        localPos,
                        0.5f
                    );
                }
            }
        }

        void OnDrawGizmos()
        {
            if (!Application.isPlaying || nodes == null)
                return;

            Gizmos.color = Color.cyan;
            foreach (var node in nodes)
            {
                if (node.bone != null)
                {
                    Gizmos.DrawWireSphere(node.currentPos, node.radius);
                    Gizmos.DrawLine(node.bone.position, node.currentPos);
                }
            }
        }

        // Public methods for runtime control
        public void ResetSoftbody()
        {
            foreach (var node in nodes)
            {
                node.bone.localPosition = node.restPos;
                node.bone.localRotation = node.restRot;
                node.currentPos = node.bone.position;
                node.previousPos = node.currentPos;
            }
        }

        public void SetPhysicsEnabled(bool enabled)
        {
            this.enabled = enabled;
            if (!enabled)
                ResetSoftbody();
        }
    }
}