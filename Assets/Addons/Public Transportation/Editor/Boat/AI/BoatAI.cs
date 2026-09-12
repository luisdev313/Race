using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat.AI
{
    public class BoatAI : EditorWindow
    {
        [Header("Boat Information")]
        public GameObject Boat;
        [Range(1, 100)]
        public float Speed = 1;
        static void DoIt()
        {
           GetWindow<BoatAI>("Boat AI");
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Boat", "Speed" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("AI Boat");
            if (btn)
            {
                Boat.AddComponent<Assets.Public_Transportation.Scripts.Boat.AI.BoatAI>().Speed = Speed;
            }
        }
    }
}