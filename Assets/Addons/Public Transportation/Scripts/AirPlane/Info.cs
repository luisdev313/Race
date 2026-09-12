using Assets.Public_Transportation.Scripts.Camera;
using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    [RequireComponent(typeof(PlaneCamera))]
    public class Info : MonoBehaviour
    {
        [Header ("Air Plane Info")]
        [Range(0,10000)]
        public float Fuel;
        [Range(0,100)]
        public float Speed=0.1f;
        [Header ("Air Plane Keys")]
        public bool[] Key;
        public KeyCode[] KeyCode = new KeyCode[]
        {
            UnityEngine.KeyCode.Z,UnityEngine.KeyCode.S,UnityEngine.KeyCode.D,UnityEngine.KeyCode.Q,UnityEngine.KeyCode.Space,UnityEngine.KeyCode.E
        };
        public string Path;
        public bool Engine;
        private void Start()
        {
            Key = new bool[KeyCode.Length];

        }
    }
}