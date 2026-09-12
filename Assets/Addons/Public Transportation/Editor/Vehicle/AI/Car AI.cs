 
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.AI
{
    public class Car_AI : EditorWindow
    {
        public GameObject Vehicle;
        [Header("AI Car Settings")]
        public Transform LookAt;
        public Transform[] Wheel;
        [Range(0f, 1f)]
        public float Speed;
        [Header("AI Light Settings")]
        public int LightGreen;
        public int LightRed;
        public bool IsMove = true, IsStop, Engine = true;
        [Header("AI Car Details")]
        public float Fuel = 1000;
        public AudioClip SoundCarWalk, SoundCarEngineOff;
  
        static void DoIt()
        {
            GetWindow<Car_AI>();
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "Vehicle","LookAt","Wheel","Speed","LightGreen","LightRed","IsMove","IsStop","Engine","Fuel","SoundCarWalk","SoundCarEngineOff"
            };
            new Class_For_All.AddOptions().AddOption(Name,this);
            var btn = GUILayout.Button("Create Car AI");
            if (btn)
            {
                var Script = Vehicle.AddComponent<Assets.Public_Transportation.Scripts.Cars.AI.Car_AI>();
                Script.LookAt = LookAt;
                Script.Speed = Speed;
                Script.LightGreen = LightGreen;
                Script.LightRed = LightRed;
                Script.IsMove = IsMove;
                Script.Engine = Engine;
                Script.SoundCarWalk = SoundCarWalk;
                Script.SoundCarEngineOff = SoundCarEngineOff;
                Script.IsStop = IsStop;
                Script.Fuel = Fuel;

            }
        }
    }
}