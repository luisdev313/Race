using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Bike
{
    [RequireComponent(typeof(BikeMove))]
    public class info : MonoBehaviour
    {
        [Header ("Bike Info ")]
        [Range(0, 10000)]
        public float Fuel=100;
        [Range (0,100)]
        public float Speed=1;
        [Header("Bike Options")]
        public bool Engine;
        public bool[] Key;
        public string Path;
        public GameObject[] Wheel;
        public KeyCode[] keyCodes = new KeyCode[]
        {
            KeyCode.Z,KeyCode.S,KeyCode.D,KeyCode.Q
        };
    }
}