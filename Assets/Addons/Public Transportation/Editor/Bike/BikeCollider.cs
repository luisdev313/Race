using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Bike
{
    public class BikeCollider : EditorWindow
    {
        public GameObject Bike;
        public GameObject[] ObjectBike;
        static void DoIt()
        {
            GetWindow<BikeCollider>();
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "Bike","ObjectBike"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Collider");
            if (btn)
            {
                Collider();
            }
        }
        void Collider()
        {
            int a;
            int b = ObjectBike.Length;
            for (a = 0; a < b; a++)
            {
                if (ObjectBike[a].GetComponent<MeshFilter>() == null)
                {
                    Debug.Log("No MeshFilter");
                }
                else
                {
                    var Script = ObjectBike[a].AddComponent<MeshCollider>();
                    Script.sharedMesh = ObjectBike[a].GetComponent<MeshFilter>().sharedMesh;
                    Script.convex = true;
                }
                if (ObjectBike[a].GetComponent<SkinnedMeshRenderer>() == null)
                {
                    Debug.Log("No SkinnedMeshRenderer");
                }
                else
                {
                    var Script = ObjectBike[a].AddComponent<MeshCollider>();
                    Script.sharedMesh = ObjectBike[a].GetComponent<SkinnedMeshRenderer>().sharedMesh;
                    Script.convex = true;
                }
            }
            Bike.AddComponent<Rigidbody>().linearDamping = 1500;
        }
    }
}