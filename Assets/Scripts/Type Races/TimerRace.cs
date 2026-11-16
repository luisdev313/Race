using Assets.Scripts.HUD;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Type_Races
{
    public class TimerRace : MonoBehaviour
    {
        [Header("Timer Add")]
        [Range(0,24)]
        public int Hours;
        [Range(0, 60)]
        public int Minute;
        [Range(0, 60)]
        public int Second;
        HUD.HUD HUD;
        // Use this for initialization
        void Update()
        {
            HUD = GameObject.FindObjectOfType<HUD.HUD>();
        }
        private void OnTriggerEnter(Collider other)
        {
            HUD.TimeAdd(Hours, Minute, Second);
        }
    }
}