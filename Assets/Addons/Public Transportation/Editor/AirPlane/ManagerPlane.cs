using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class ManagerPlane : EditorWindow
    {
        [MenuItem("Engine/Public Transportation/AirPlane/Manager Plane")]
        static void DoIt()
        {
            GetWindow<ManagerPlane>("Manager Plane");
        }
        private void OnGUI()
        {
            var table = new Class_For_All.AddOptions();
            table._Button();
            var btn1 = GUILayout.Button("Fire Effect",table.Button);
            var btn2 = GUILayout.Button("Collider Plane", table.Button);
            var btn3 = GUILayout.Button("Plane Move", table.Button);
            var btn4 = GUILayout.Button("Rocket Plane", table.Button);
            var btn5 = GUILayout.Button("Audio Air Plane",table.Button);
            if (btn1)
            {
                Call( new Fire_Effect());
            }
            if (btn2)
            {
                Call(new ColliderPlane());
            }
            if (btn3)
            {
                Call(new PlaneMove());
            }
            if (btn4)
            {
                Call(new RocketPlane());
            }
            if (btn5)
            {
                Call(new AudioAirPlane());
            }
        }
        void Call(EditorWindow editor)
        {
            editor.Show();
        }
    }
}