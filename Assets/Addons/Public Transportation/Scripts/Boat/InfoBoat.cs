using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat
{
    public class InfoBoat : MonoBehaviour
    {
        [Header("Info Boat")]
        [Range(0, 1000)]
        public float Fuel=100;
        public bool Engine;
        [Range(0, 100)]
        public float Speed=1;
        public bool[] Key;
        public KeyCode[] KeyCode;
        public string Path;
        public Vector3[] Move = new Vector3[]
        {
            Vector3.forward,
            Vector3.back,
        };
        public Vector3[] Rotation = new Vector3[]
        {
            Vector3.up,
            Vector3.down
        };
        [Range(0, 10)]
        public float DeleteFuel = 0.01F;
    }
}