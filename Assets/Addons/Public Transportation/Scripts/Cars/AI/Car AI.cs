using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class Car_AI : MonoBehaviour
    {
        [Header("AI Car Settings")]
        public Transform LookAt;
        public Transform[] Wheel;
        public float Speed;
        [Header("AI Light Settings")]
        public int LightGreen;
        public int LightRed;
        int LightTimer=100;
        public bool IsMove=true, IsStop,Engine=true;
        [Header("AI Car Details")]
        public float Fuel = 1000;
        public AudioClip SoundCarWalk, SoundCarEngineOff;
        public GameObject Audio;
        bool SoundPlay = false;
        private void Start()
        {
            GetPosition();
            GetTimerLight();
           
        }
        private void Awake()
        {
            GetAudio();
        }
        void GetTimerLight()
        {
            LightGreen = LightTimer;
            LightRed = LightTimer;
        }
        
        void GetPosition()
        {
            LookAt = GameObject.Find("Road Car 1 Start").transform;
        }
        void GetAudio()
        {
            Audio = new GameObject();
            var AudioSources = new GameObject();
            Audio = AudioSources;
            AudioSources.name = "Audio Car";
            AudioSources.transform.SetParent(transform);
            var AudioSource = AudioSources.AddComponent<AudioSource>();
   
        }
        private void Update()
        {
            FuelValue();
            Validate();
            Sound();
        }
        void Validate()
        {
            if(Engine == true)
            {
                if (IsStop == true)
                {
                    Engine = false;
                }
                else
                {
                    Engine = true;
                    if (IsMove == false) ;
                    else
                    {
                        if (IsMove == true)
                        {
                            MoveCar();
                        }
                    }
                }
            }
     
        }
        void FuelValue()
        {
            if (Fuel >0)
            {
                Engine = true;
                Fuel -= 0.1f;
            }
            else
            {
              Engine = false;
            }
        }
        void MoveCar()
        {
            transform.LookAt(LookAt);
            transform.Translate(Vector3.forward * Speed);
            int a;
            int b = Wheel.Length;
            for (a = 0; a < b; a++)
            {
                Wheel[a].Rotate(Vector3.right * Speed * Time.deltaTime);
            }
        }
        public void LightTrafficManager()
        {
            if (LightRed > 0 && LightRed <= LightTimer)
            {
                LightRed--;          // Red light — increment (add value)
                IsMove = false;      // Red light — stop
            }
            else
            {
                if (LightGreen > 0 && LightGreen <= LightTimer)
                {
                    LightGreen--;
                
                    IsMove = true;       // Green light — go
                }
                else
                {
                    if(LightGreen <= 0)
                    {
                        GetTimerLight();
                    }
                }
            }
        }
        void Sound()
        {
            var AudioSource = Audio.GetComponent<AudioSource>();

            if (Engine == true)
            {
                if (SoundPlay == false) // ← was: true
                {
                    AudioSource.clip = SoundCarWalk;
                    AudioSource.Play();
                    SoundPlay = true;  // ← was: false
                }
            }
            else
            {
                if (SoundPlay == true) // ← was: false
                {
                    AudioSource.clip = SoundCarEngineOff;
                    AudioSource.Play();
                    SoundPlay = false; // ← was: true
                }
            }
        }
    }
}