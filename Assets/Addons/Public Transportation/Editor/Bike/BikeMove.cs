using Assets.Public_Transportation.Scripts.Bike;
using System.Collections;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Bike
{
    public class BikeMove : EditorWindow
    {
        [Header("Bike Info")]
        [Range(0, 10000)]
        public float Fuel = 100;
        [Range(0, 100)]
        public float Speed = 1;
        [Header("Bike Options")]
        public bool Engine;
        public bool[] Key;
        public string Path;
        public GameObject[] Wheel;
        public KeyCode[] keyCodes = new KeyCode[]
        {
            KeyCode.Z,KeyCode.S,KeyCode.D,KeyCode.Q
        };
        public GameObject Bike;
    
        static void ShowBike()
        {
            GetWindow<BikeMove>().Show();
        }
        private void OnGUI()
        {
            string[] Name = new string[] 
            {
                "Fuel",
                "Speed",
                "Engine",
                "Key",
                "Wheel",
                "Bike"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Move On Bike");
            if (btn)
            {
                _Bike();
            }
        }
        void _Bike()
        {
           var Script= Bike.AddComponent<info>();
            Script.Fuel = Fuel;
            Script.Speed = Speed;
            Script.Key = Key;
            Script.Engine = Engine;
            Script.Key = Key;
            Script.Wheel = Wheel;
        }
    }
}