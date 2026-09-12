using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class Fire_Effect : EditorWindow
    {
        public GameObject[] ObjectFire;
        public GameObject Plane;
        public Object Fire;
 
        static void DoIt()
        {
            GetWindow<Fire_Effect>("Fire");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "ObjectFire","Plane"
            };
            Fire = AssetDatabase.LoadAssetAtPath<Object>("Assets/Public Transportation/Add ons/Luke Peek/Realistic Fire/Prefabs/Style 1/Fire.prefab");
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Fire On Plane");
            var btn2 = GUILayout.Button("Attach Script Manager Fire With Plane");
            if (btn)
            {
                PlaneFire();
            }
            if (btn2)
            {
                ManagerFirePlane();
            }
        }
        void PlaneFire()
        {
            int a;
            int b = 2;
            ObjectFire = new GameObject[b];
            for (a = 0; a < b; a++)
            {
                var obj = Instantiate(Fire) as GameObject;
                obj.name = Fire.name;
                obj.transform.SetParent(Plane.transform);
                obj.transform.localPosition = Vector3.zero;
                ObjectFire[a] = obj;
            }
        }
        void ManagerFirePlane()
        {
            Plane.AddComponent<Assets.Public_Transportation.Scripts.AirPlane.FirePlane>().Fire = ObjectFire;
        }
    }
}