using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle
{
    public class VehicleCollider : EditorWindow
    {
        public GameObject Vehicle;
        public GameObject[] VehicleObject;
 
        static void DoIt()
        {
          GetWindow<VehicleCollider>("Vehicle Collider");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "VehicleObject","Vehicle"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Add Collider");
            if(btn)
            {
                Colliders();
            }
        }
        void Colliders()
        {
            int a;
            int b = VehicleObject.Length;
            for (a = 0; a < b; a++)
            {
                VehicleObject[a].AddComponent<MeshCollider>().convex= true;
            }
            Vehicle.AddComponent<Rigidbody>().mass = 100;
        }
    }
}