using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle
{
    public class AudioCar : EditorWindow
    {
        public GameObject Vehicle;
        public AudioClip EngineOn, EngineOff, EngineRun;
 
        static void DoIt()
        {
           GetWindow<AudioCar>("Audio Car");
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Vehicle", "EngineOn","EngineRun", "EngineOff" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Audio Car");
            if (btn)
            {
              CreateAudioCar();
            }
        }
        void CreateAudioCar()
        {
             var Script = Vehicle.AddComponent<Assets.Public_Transportation.Scripts.Cars.AudioCar>();
             Script.EngineOn = EngineOn;
             Script.EngineOff = EngineOff;
             Script.EngineRun = EngineRun;
        }
    }
}