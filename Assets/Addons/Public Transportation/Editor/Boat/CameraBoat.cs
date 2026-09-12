using Assets.Public_Transportation.Scripts.Camera;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat
{
    public class CameraBoat : EditorWindow
    {
        public GameObject Boat;
 
        static void DoIt()
        {
            GetWindow<CameraBoat>("Camera Boat");
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Boat" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Camera Boat");
            if (btn)
            {
                Boat.AddComponent<BoatCamera>();
            }
        }
    }
}