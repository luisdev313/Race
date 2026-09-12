using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle
{
    public class Camera : EditorWindow
    {
        [Header("Vehicle Settings")]
        public GameObject Vehicle;
        [Header("Camera Settings")]
        [Range(0.1f, 10f)]
        public float MoveSpeedCamera = 1f;
 
        static void DoIt()
        {
           GetWindow<Camera>("Camera");
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Vehicle", "MoveSpeedCamera" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Camera");
            if (btn)
            {
              var Script=  Vehicle.AddComponent<Scripts.Camera.VehicleCamera>();
                Script.MoveSpeedCamera = MoveSpeedCamera;
                Script.Vehicle = Vehicle;
            }
        }
    }
}