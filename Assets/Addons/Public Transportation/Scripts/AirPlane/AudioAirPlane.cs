using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    public class AudioAirPlane : MonoBehaviour
    {
        public AudioSource audioPlane,AudioRocket;
        public AudioClip clipAudioPlane,clipAudioRocket;
        bool Rocket = false;
        public string Path;
        public bool Key;
        public KeyCode keyCode = KeyCode.Mouse0;
        Info info;
        private void Start()
        {
            GetInfo();
        }
        void GetInfo()
        {
            info = new Info();
            SetAudio();
        }
        void SetAudio()
        {
            if(info.Engine == true)
            {
                audioPlane.clip = clipAudioPlane;
                audioPlane.Play();
            }
        }
        private void Update()
        {
            if (File.Exists(Path)) ;
            else
            {
                Key = Input.GetKey(keyCode);
                if (Key) 
                {
                    if(Rocket == false)
                    {
                        AudioRocket.clip = clipAudioRocket;
                        AudioRocket.Play();
                        Rocket=true;
                    }
                }
            }
        }
    }
}