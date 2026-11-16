using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class RaceBluePrint : EditorWindow
    {
        [Header("Race Data")]
        public Sprite RacePicture;
        public Object[] Race;
        public string NameRace;
        public int Lap;
        public Object[] Drivers;
        public bool Sparse;
        public bool Cloudy;
        public bool Overcast;
        public bool Stormy;
        public float Length;
        public int Hours;
        [MenuItem("Engine/Race Blue Print")]
        static void DoIt()
        {
            GetWindow<RaceBluePrint>("Race Blue Print");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                 "RacePicture",
                 "Race",
                 "NameRace",
                 "Lap",
                 "Drivers",
                    "Sparse",
                    "Cloudy",
                    "Overcast",
                    "Stormy",
                    "Length",
                    "Hours"
            };
            Options(Name);
            var btn = GUILayout.Button("Create Blue Print");
            if (btn)
            {
                var obj = new GameObject();
                obj.name = $"{NameRace}_Race";
                var Scripts = obj.AddComponent < Assets.Scripts.Race.RaceBluePrint>();
                Scripts.RacePicture = RacePicture;
                Scripts.Race = Race;
                Scripts.NameRace = NameRace;
                Scripts.Lap = Lap;
                Scripts.Drivers = Drivers;
                Scripts.Sparse = Sparse;
                Scripts.Cloudy = Cloudy ;
                Scripts.Overcast = Overcast;
                Scripts.Stormy = Stormy;
                Scripts.Length = Length;
                
            }
        }
        void Options(string[] Options)
        {
            int a;
            int b = Options.Length;
            for(a= 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Options[a]);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}