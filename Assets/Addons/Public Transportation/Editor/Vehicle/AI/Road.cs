using System.IO;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.AI
{
    public class Road : EditorWindow
    {
        public int Count;
 
        static void DoIt()
        {
            GetWindow<Road>("Road Car");
      
        }
          void Roads()
        {
            var Files = $"Assets/Public Transportation/Temp/CountRoad.Json";
            if (File.Exists(Files))
            {
                var data = JsonUtility.FromJson<RoadData>(File.ReadAllText(Files));
                Count = data.Count;
            }
        }
        private void OnGUI()
        {
            Roads();
    
            var Files = $"Assets/Public Transportation/Temp/CountRoad.Json";
            var BTN = GUILayout.Button("Create Road Car");
            if (BTN)
            {
                var data = new RoadData();
                var op = Count + 1;
                Count=op;
                data.Count = Count;
                var road = new GameObject();
                road.name = $"Road Car {Count}";
                road.AddComponent<Assets.Public_Transportation.Scripts.Cars.AI.Road_Car>();
                File.WriteAllText(Files, JsonUtility.ToJson(data));
            }
        }
    }
}
public class RoadData
{
    public int Count;
}