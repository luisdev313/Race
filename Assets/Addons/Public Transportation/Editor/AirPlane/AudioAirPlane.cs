using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.AirPlane
{
    public class AudioAirPlane : EditorWindow
    {
        public GameObject AirPlane;
        public AudioSource audioPlane, AudioRocket;
        public AudioClip clipAudioPlane, clipAudioRocket;
        public string Path;
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "AirPlane","clipAudioPlane","clipAudioRocket","Path"
            };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Audio Plane");
            var btn2 = GUILayout.Button("Add Audio Plane");
            if (btn)
            {
                CreateAudioPlane();
            }
            if (btn2)
            {
                AddAudio();
            }
        }
        void CreateAudioPlane()
        {
            var AudioPlane = new GameObject();
            AudioPlane.name = "Audio Plane";
            AudioPlane.transform.SetParent(AirPlane.transform);
            audioPlane = AudioPlane.AddComponent<AudioSource>();
            var AudioPlaneRocket = new GameObject();
            AudioPlaneRocket.name = "Audio Plane Rocket";
            AudioPlaneRocket.transform.SetParent(AirPlane.transform);
            AudioRocket = AudioPlaneRocket.AddComponent<AudioSource>();
        }
        void AddAudio()
        {
            var Script = AirPlane.AddComponent<Assets.Public_Transportation.Scripts.AirPlane.AudioAirPlane>();
            Script.audioPlane = audioPlane;
            Script.clipAudioPlane = clipAudioPlane;
            Script.AudioRocket = AudioRocket;
            Script.Path = Path;
            Script.clipAudioRocket= clipAudioRocket;
        }
    }
}