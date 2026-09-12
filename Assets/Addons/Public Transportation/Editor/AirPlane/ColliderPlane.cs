using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class ColliderPlane : EditorWindow
    {
        public GameObject[] PlaneObject;
        public GameObject Plane;
        static void DoIt()
        {
          GetWindow<ColliderPlane>();
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "PlaneObject","Plane"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Collider Plane");
            if (btn)
            {
                               Collider();
            }
        }
        void Collider()
        {
            int a;
            int b = PlaneObject.Length;
            for(a=0;a<b;a++)
            {
                if (PlaneObject[a].GetComponent<MeshFilter>() == null)
                {
                    Debug.Log("No MeshFilter");
                }
                else
                {
                  var Script =   PlaneObject[a].AddComponent<MeshCollider>();
                    Script.sharedMesh = PlaneObject[a].GetComponent<MeshFilter>().sharedMesh;
                    Script.convex = true;
                }
                if (PlaneObject[a].GetComponent<SkinnedMeshRenderer>() == null)
                {
                    Debug.Log("No SkinnedMeshRenderer");
                }
                else
                {
                    var Script = PlaneObject[a].AddComponent<MeshCollider>();
                    Script.sharedMesh = PlaneObject[a].GetComponent<SkinnedMeshRenderer>().sharedMesh;
                    Script.convex = true;
                }
            }
            Plane.AddComponent<Rigidbody>().linearDamping = 1500;
        }
    }
}