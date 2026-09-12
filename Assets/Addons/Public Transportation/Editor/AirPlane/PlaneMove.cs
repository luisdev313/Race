using Assets.Public_Transportation.Scripts.AirPlane;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class PlaneMove : EditorWindow
    {
        [Header("Air Plane Info")]
        [Range(0, 10000)]
        public float Fuel;
        [Range(0, 100)]
        public float Speed = 1;
        [Header("Air Plane Keys")]
        public bool[] Key;
        public KeyCode[] KeyCode = new KeyCode[]
        {
            UnityEngine.KeyCode.Z,UnityEngine.KeyCode.S,UnityEngine.KeyCode.D,UnityEngine.KeyCode.Q,UnityEngine.KeyCode.Space,UnityEngine.KeyCode.E
        };
        public string Path;
        public bool Engine;
        public GameObject Plane;
 
        static void DoIt()
        {
            GetWindow< PlaneMove>("Plane Move");
        }
        private void OnGUI()
        {
            string[] Name = new string[] 
            {
                "Fuel","Speed","Key","KeyCode","Path","Engine","Plane"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Plane Move");
            if (btn)
            {
                Content();
            }
        }
        void Content()
        {
            var objects = Plane.AddComponent<Info>();
            objects.Fuel = Fuel;
            objects.Speed = Speed;
            objects.Key = Key;
            objects.KeyCode = KeyCode;
            objects.Engine = Engine;
           Plane.AddComponent<Assets.Public_Transportation.Scripts.AirPlane.PlaneMove>();
        }
    }
}