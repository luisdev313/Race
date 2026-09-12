using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat.AI
{
    public class BoatRoad : EditorWindow
    {
        //Road Boat 1
        public int CountBoat;
        string AssetFolder = $"Assets/Public Transportation/Temp/CountRoadBoat.json";
        static void DoIt()
        {
            GetWindow<BoatRoad>("Boat Road");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "CountBoat"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var Btn = GUILayout.Button("Create Boat Road");
            if (Btn)
            {
                Content();
            }
        }
        void Content()
        {
            var Data = new BoatRoadData()
            {
                Count = CountBoat
            };
            CountBoat++;
            var RoadBoat = new GameObject();
            RoadBoat.name = $"Road Boat {CountBoat}";
            RoadBoat.AddComponent<Assets.Public_Transportation.Scripts.Boat.AI.RoadBoat>();
            var ToJson = JsonUtility.ToJson(Data);
            System.IO.File.WriteAllText(AssetFolder, ToJson);
        }
        void LoadData()
        {
            if (System.IO.File.Exists(AssetFolder))
            {
                var Json = System.IO.File.ReadAllText(AssetFolder);
                var Data = JsonUtility.FromJson<BoatRoadData>(Json);
                CountBoat = Data.Count;
            }
        }
        private void OnEnable()
        {
            LoadData();
        }
    }
    public class BoatRoadData
    {
        public int Count;
    }
}