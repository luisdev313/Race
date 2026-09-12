using System.Collections;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.World
{
    public class Time___Date : MonoBehaviour
    {
        [Header("Day System")]
        [Range (0,24)]
        public int Hour;
        [Range (0,60)]
        public int Minute;
        [Range(0, 60)]
        public int Second;
        [Header("Date System")]
        [Range(1,31)]
        public int Day;
        [Range(1,12)]
        public int Month;
        [Range(1900, 3000)]
        public int Year;
    }
}