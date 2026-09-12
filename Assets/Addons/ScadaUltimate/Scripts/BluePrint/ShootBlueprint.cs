using System.Collections;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.BluePrint
{
    public class ShootBlueprint : MonoBehaviour
    {
        public Mesh MeshShoot;
        Vector3 Scale = new Vector3(0.1f, 0.1f, 0.1f);
        public Shader ShootShader;
        public bool IsGlass;
        private void Start()
        {
            MeshShoot = CreatePlaneMesh();
        }

        Mesh CreatePlaneMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "PlaneMesh";

            // ✅ 4 corners of the plane
            Vector3[] vertices = new Vector3[]
            {
        new Vector3(-0.5f, 0f, -0.5f), // bottom-left
        new Vector3( 0.5f, 0f, -0.5f), // bottom-right
        new Vector3(-0.5f, 0f,  0.5f), // top-left
        new Vector3( 0.5f, 0f,  0.5f)  // top-right
            };

            // ✅ 2 triangles forming the plane quad
            int[] triangles = new int[]
            {
        0, 2, 1,
        2, 3, 1
            };

            // ✅ UV mapping
            Vector2[] uv = new Vector2[]
            {
        new Vector2(0, 0),
        new Vector2(1, 0),
        new Vector2(0, 1),
        new Vector2(1, 1)
            };

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uv;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private void OnTriggerEnter(Collider other)
        {
            BuilderShoot(other);
        }

        void BuilderShoot(Collider other)
        {
            var mat = new Material(ShootShader);
            mat.name = "BulletShoot";
            mat.shader = ShootShader;
            if(IsGlass == true)
            {
                mat.SetInteger("_ISGLASS",1);
            }
            else
            {
                if(IsGlass== false)
                {
                    mat.SetInteger("_ISGLASS", 0);
                }
            }
            var shoot = new GameObject();
            shoot.name = "BulletShoot";
            shoot.transform.position = new Vector3(other.transform.position.x,0, other.transform.position.z);

            var meshRender = shoot.AddComponent<MeshRenderer>();
            meshRender.sharedMaterial = mat;

            // ✅ Plane mesh assigned here
            shoot.AddComponent<MeshFilter>().mesh = MeshShoot;
            shoot.transform.localScale = Scale;
        }
    }
}