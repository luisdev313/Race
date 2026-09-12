using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Bike
{
    public class AudioBike : EditorWindow
    {
        public GameObject AirBike;
        public AudioSource audioBike, AudioRocket;
        public AudioClip clipAudioBike, clipAudioRocket;
        public string Path;
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "AirBike","clipAudioBike","clipAudioRocket","Path"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Audio Bike");
            var btn2 = GUILayout.Button("Add Audio Bike");
            if (btn)
            {
                CreateAudioBike();
            }
            if (btn2)
            {
                AddAudio();
            }
        }
        void CreateAudioBike()
        {
            var AudioBike = new GameObject();
            AudioBike.name = "Audio Bike";
            AudioBike.transform.SetParent(AirBike.transform);
            audioBike = AudioBike.AddComponent<AudioSource>();
            var AudioBikeRocket = new GameObject();
            AudioBikeRocket.name = "Audio Bike Rocket";
            AudioBikeRocket.transform.SetParent(AirBike.transform);
            AudioRocket = AudioBikeRocket.AddComponent<AudioSource>();
        }
        void AddAudio()
        {
            var Script = AirBike.AddComponent<Assets.Public_Transportation.Scripts.Bike.AudioBike>();
            Script.audioBike = audioBike;
            Script.clipAudioBike = clipAudioBike;
        }
    }
}