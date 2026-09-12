using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class RocketPlane : EditorWindow
    {
        public Object FireRocket;
        public Transform[] Rocket;
        public GameObject Plane;
        public GameObject[] Target;
  
        static void DoIt()
        {
           GetWindow<RocketPlane>().Show();
        }
        private void OnGUI()
        {
            FireRocket = AssetDatabase.LoadAssetAtPath<Object>("Assets/Public Transportation/Add ons/Luke Peek/Realistic Fire/Prefabs/Style 2/Missile.prefab");
            string[] Name = new string[] 
            {
                "FireRocket","Rocket","Plane","Target"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Rocket Plane");
            var btn2 = GUILayout.Button("Create Enemy For Plane");
            if (btn)
            {
                RocketPlanes();
            }
            if (btn2)
            {
                EnemyPlane();
            }
        }
        void RocketPlanes()
        {
            int a;
            int b = Rocket.Length;
            Rocket = new Transform[b];
            for (a = 0; a < b; a++)
            {
                var obj = Instantiate(FireRocket) as GameObject;
                obj.name = "Fire Rocket";
                obj.transform.SetParent(Plane.transform);
               var Script= Plane.AddComponent < Assets.Public_Transportation.Scripts.AirPlane.RocketPlane>();
                Script.Rocket = Rocket;
            }
        }
        void EnemyPlane()
        {
            int a;
            int b = Target.Length;
            for(a = 0; a < b; a++)
            {
                Target[a].tag = "Enemy_Plane";
            }
        }
    }
}