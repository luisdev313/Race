using Codice.CM.SEIDInfo;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.Manager
{
    public class Manager_Vehicle : EditorWindow
    {
        public bool NextPage;
        [MenuItem("Engine/Public Transportation/Vehicle/Manager Vehicle")]
        static void DoIt()
        {
            GetWindow<Manager_Vehicle>("Manager Vehicle");

        }
        private void OnGUI()
        {
            if (NextPage == false)
            {
                Page1();
            }
            else
            {
                if (NextPage == true)
                {
                    Page2();
                }
            }
            void Page2()
            {
                var a = new Class_For_All.AddOptions();
                a._Title();
                a._Button();
                GUILayout.Label("Manager Vehicle AI", a.Title);
                var btn = GUILayout.Button("Road", a.Button);
                var btn2 = GUILayout.Button("Light Car", a.Button);
                var btn3 = GUILayout.Button("Car AI", a.Button);
                var btn5 = GUILayout.Button("Car Paint", a.Button);
                var btn4 = GUILayout.Button("Back Page", a.Button);
                if (btn5)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.AI.CarPaint());
                }
                if (btn)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.AI.Road());
                }
                if (btn2)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.AI.LightCar());
                }
                if (btn3)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.AI.Car_AI());
                }
                if (btn4)
                {
                    NextPage= false;
                }
            }
            void Page1()
            {
                var a = new Class_For_All.AddOptions();
                a._Title();
                a._Button();
                GUILayout.Label("Manager Vehicle Player", a.Title);
                var btn1 = GUILayout.Button("Audio Car", a.Button);
                var btn2 = GUILayout.Button("Builder Car Player", a.Button);
                var btn3 = GUILayout.Button("Camera Car", a.Button);
                var btn4 = GUILayout.Button("Light Vehicle", a.Button);
                var btn5 = GUILayout.Button("Vehicle Collider", a.Button);
                var btn6 = GUILayout.Button("Next Page", a.Button);
                var btn7 = GUILayout.Button("Car Paint", a.Button);
                if (btn7)
                {
                    //ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.PaintCar());
                }
                if (btn1)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.AudioCar());
                }
                if (btn2)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.BuilderCarPlayer());
                }
                if (btn3)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.Camera());
                }
                if (btn4)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.LightVehicle());
                }
                if (btn5)
                {
                    ShowWindow(new Assets.Public_Transportation.Editor.Vehicle.VehicleCollider());
                }
                if (btn6)
                {
                    NextPage = true;
                }
            }
            void ShowWindow(EditorWindow window)
            {
                window.Show();
            }
        }
    }
}