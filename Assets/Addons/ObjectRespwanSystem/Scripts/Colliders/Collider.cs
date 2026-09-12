using System.Collections;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Colliders
{
    public class Collider : MonoBehaviour
    {
        public bool Object;
        public bool Player;
        public bool Tree;
        public PhysicsMaterial _Player;
        public PhysicsMaterial _Object;
        public PhysicsMaterial _Tree;
        public GameObject[] Objects;
        private void Start()
        {
            Manager();
        }
        void Manager()
        {
            if (Object == true)
            {
                CreateObjectCollider();
            }
            else
            {
                if (Player == true)
                {
                    CreateCollider();
                }
                else
                {
                    if (Tree == true)
                    {
                        CreateTreeCollider();
                    }
                }
            }
            void CreateCollider()
            {
                int a;
                int b = Objects.Length;
                for (a = 0; a < b; a++)
                {
                    if (Objects[a].GetComponent<SkinnedMeshRenderer>() == true)
                    {
                        var Script = Objects[a].AddComponent<MeshCollider>();
                        Script.sharedMesh = Objects[a].GetComponent<SkinnedMeshRenderer>().sharedMesh;
                        Script.sharedMaterial = _Player;
                    }
                }
            }
            void CreateObjectCollider()
            {
                int a;
                int b = Objects.Length;
                for (a = 0; a < b; a++)
                {
                    if (Objects[a].GetComponent<MeshFilter>() == true)
                    {
                        var Script = Objects[a].AddComponent<MeshCollider>();
                        Script.sharedMesh = Objects[a].GetComponent<MeshFilter>().sharedMesh;
                        Script.sharedMaterial = _Object;
                    }
                }
            }
            void CreateTreeCollider()
            {
                int a;
                int b = Objects.Length;
                for (a = 0; a < b; a++)
                {
                    if (Objects[a].GetComponent<MeshFilter>() == true)
                    {
                        var Script = Objects[a].AddComponent<MeshCollider>();
                        Script.sharedMesh = Objects[a].GetComponent<MeshFilter>().sharedMesh;
                        Script.sharedMaterial = _Tree;
                    }
                }
            }
        }
    }
}