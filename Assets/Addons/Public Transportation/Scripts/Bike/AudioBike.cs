using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Bike
{
    public class AudioBike : MonoBehaviour
    {
        public AudioSource audioBike;
        public AudioClip clipAudioBike;
        info info;
        private void Start()
        {
            GetInfo();
        }
        void GetInfo()
        {
            info = new info();
            SetAudio();
        }
        void SetAudio()
        {
            if (info.Engine == true)
            {
                audioBike.clip = clipAudioBike;
                audioBike.Play();
            }
        }
 

    }
}