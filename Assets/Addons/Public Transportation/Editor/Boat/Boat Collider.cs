using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat
{
    public class Boat_Collider : EditorWindow
    {
        public GameObject Boat;
        public GameObject[] Boat_Objects;
 
        static void DoIt()
        {
          GetWindow<Boat_Collider>("Boat Collider");
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Boat", "Boat_Objects" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Add Collider On Boat");
            if (btn)
            {
                Content();
            }
        }
        void Content()
        {
            int a;
            int b = Boat_Objects.Length;
            for (a = 0; a < b;a++)
            {
                if (Boat_Objects[a].GetComponent<SkinnedMeshRenderer>() != null)
                {
                  var Collider=  Boat_Objects[a].AddComponent<MeshCollider>();
                  Collider.sharedMesh = Boat_Objects[a].GetComponent<SkinnedMeshRenderer>().sharedMesh;
                  Collider.convex = true;
                }
                if (Boat_Objects[a].GetComponent<MeshFilter>() != null)
                {
                    var Collider = Boat_Objects[a].AddComponent<MeshCollider>();
                    Collider.sharedMesh = Boat_Objects[a].GetComponent<MeshFilter>().sharedMesh;
                    Collider.convex = true;
                }
            }
            var Script = Boat.AddComponent<Rigidbody>();
            // Freeze Position - Y axis is checked in your Inspector
            Script.constraints = RigidbodyConstraints.FreezePositionY;

            // Freeze Rotation - Y axis is checked in your Inspector
            Script.constraints |= RigidbodyConstraints.FreezeRotationY;
        }
    }
}