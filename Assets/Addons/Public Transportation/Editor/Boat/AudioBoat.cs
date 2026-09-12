using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat
{
    public class AudioBoat : EditorWindow
    {
        public GameObject AirBoat;
        public AudioSource audioBoat;
        public AudioClip clipAudioBoat;
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "AirBoat","clipAudioBoat"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Audio Boat");
            var btn2 = GUILayout.Button("Add Audio Boat");
            if (btn)
            {
                CreateAudioBoat();
            }
            if (btn2)
            {
                AddAudio();
            }
        }
        void CreateAudioBoat()
        {
            var AudioBoat = new GameObject();
            AudioBoat.name = "Audio Boat";
            AudioBoat.transform.SetParent(AirBoat.transform);
            audioBoat = AudioBoat.AddComponent<AudioSource>();
        }
        void AddAudio()
        {
            var Script = AirBoat.AddComponent<Assets.Public_Transportation.Scripts.Boat.AudioBoat>();
            Script.audioBoat = audioBoat;
            Script.clipAudioBoat = clipAudioBoat;
        }
    }
}