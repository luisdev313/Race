using Assets.Public_Transportation.Scripts.Boat;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat
{
    public class BoatMove : EditorWindow
    {
        [Header("Info Boat")]
        [Range(0, 1000)]
        public float Fuel = 100;
        public bool Engine;
        [Range(0, 100)]
        public float Speed = 1;
        [Range(0, 10)]
        public float DeleteFuel = 0.01F;
        [Header ("File Key")]
        public string Path;
        [Header ("Boat")]
        public GameObject Boat;
 
        static void DoIt()
        {
            GetWindow<BoatMove>("Boat Move");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "Fuel","Engine","Speed","DeleteFuel","Path","Boat"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Boat");
            if (btn)
            {
                Content();
            }
        }
        void Content()
        {
            var Source = Boat.AddComponent<InfoBoat>();
            Source.Fuel = Fuel;
            Source.Engine = Engine;
            Source.Speed = Speed;
            Source.DeleteFuel = DeleteFuel;
            Source.Path = Path;
            Boat.AddComponent < Assets.Public_Transportation.Scripts.Boat.BoatMove>();
        }
    }
}