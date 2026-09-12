using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat
{
    public class AudioBoat : MonoBehaviour
    {
        public AudioSource audioBoat;
        public AudioClip clipAudioBoat;
        InfoBoat info;
        private void Start()
        {
            GetInfo();
        }
        void GetInfo()
        {
            info = new InfoBoat();
            SetAudio();
        }
        void SetAudio()
        {
            if (info.Engine == true)
            {
                audioBoat.clip = clipAudioBoat;
                audioBoat.Play();
            }
        }
    }
}