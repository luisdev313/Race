using System.Collections;
using UnityEngine;

namespace Assets.Scripts.MusicEffect
{
    public class MusicEffect : MonoBehaviour
    {
        [Header("Data")]
        public AudioClip audio;
        public TMPro.TextMeshProUGUI NameMusic;
        private void Start()
        {
            CreateMusic();
        }
        void CreateMusic()
        {
            var Music = new GameObject().AddComponent<AudioSource>();
            Music.name = "Music";
            Music.clip = audio;
            Music.Play();
            NameMusic.text = audio.name;
        }
    }
}