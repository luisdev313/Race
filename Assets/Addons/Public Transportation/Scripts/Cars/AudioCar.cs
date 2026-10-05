using Assets.PublicTransportation.Scripts.Info;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars
{
    public class AudioCar : MonoBehaviour
    {
        public Info Info;
        public AudioClip EngineOn, EngineOff, EngineRun;
        public AudioSource EngineSound;
        [Range(0,1)]
        public float Volume;
        private void Start()
        {
            GetData();

        }
        private void Update()
        {
            EngineSound.volume = Volume;
            ControllerKey();
        }
        void GetData()
        {
            Info = GetComponent<Info>();
            CreateSounds();
        }
        void CreateSounds()
        {
            var audio = new GameObject();
            audio.transform.SetParent(transform);
            audio.name = "Audio Engine";
            var Script = audio.AddComponent<AudioSource>();
            EngineSound = Script;
        }
        void Engine()
        {
            if (Info.EngineOn == true)
            {
                EngineSound.clip = EngineOn;
                EngineSound.Play();
            }
            else
            {
                if (Info.EngineOn == false)
                {
                    EngineSound.clip = EngineOff;
                    EngineSound.Play();
                }
            }
        }
        public void RunEngine()
        {
            if (EngineSound.clip == EngineRun) ;
            else
            {
                EngineSound.clip = EngineRun;
                EngineSound.Play();
            }
        }
        void ControllerKey()
        {
            if (File.Exists(Info.ControlsFilePath)) ;
            else
            {
                var Key = Input.GetKey(KeyCode.E);
                if (Key)
                {
                    if (Info.EngineOn == true)
                    {
                        Info.EngineOn = false;
                        Engine();
                    }
                    else
                    {
                        if (Info.EngineOn == false)
                        {
                            Info.EngineOn = true;
                            Engine();
                        }
                    }
                }
            }
        }
    }
}