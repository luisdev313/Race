using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Race
{
    public class RaceBluePrint : MonoBehaviour
    {
        [Header("Race Data")]
        public Sprite RacePicture;
        public Object[] Race;
        public string NameRace;
        [Range(1,10)]
        public int Lap;
        public Object[] Drivers;
        public bool Sparse;
        public bool Cloudy;
        public bool Overcast;
        public bool Stormy;
        public float Length;
        [Range(1, 24)]
        public int Hours;
        public DriverBluePrint[] RespwanCar;
    }
}