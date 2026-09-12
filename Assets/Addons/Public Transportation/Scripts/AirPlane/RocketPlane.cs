using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    public class RocketPlane : MonoBehaviour
    {
        public Transform[] Target;
        public Transform[] Rocket;
        public GameObject[] FireRocket;
        public string Path;
        public bool[] Key;
        public KeyCode[] KeyCode = new KeyCode[]
        {
            UnityEngine.KeyCode.Mouse0
        };
        public float Speed = 0.4F;
        public bool IsShoot;

        private void Start()
        {
            GetTarget();
            int a;
            int b = FireRocket.Length;
            for(a = 0; a < b; a++)
            {
                FireRocket[a].SetActive(false);
            }
            Key = new bool[KeyCode.Length];
        }

        void GetTarget()
        {
            var source = GameObject.FindGameObjectsWithTag("Enemy_Plane");
            Target = new Transform[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                Target[i] = source[i].transform;
            }
        }

        private void Update()
        {
            // FIX 4: Removed the erroneous semicolon — now correctly skips
            //        shooting input while the file exists.
            if (!File.Exists(Path))
            {
                Key[0] = Input.GetKey(KeyCode[0]);
                if (Key[0])
                {
                    IsShoot = true;
                }
            }

            Shoot();
        }

        void Shoot()
        {
            if (IsShoot == true) { 

            // FIX 3: Refresh targets each shot so stale/destroyed entries
            //        don't cause NullReferenceExceptions.
            GetTarget();

            // FIX 2: Use the smaller of the two array lengths to prevent
            //        mismatched Rocket/Target index access.
            int count = Mathf.Min(Rocket.Length, Target.Length);

            for (int i = 0; i < count; i++)
            {
                    // FIX 1: Translate is now INSIDE the loop (proper braces).
                    try
                    {
                        Rocket[i].transform.SetParent(transform);
                        Rocket[i].LookAt(Target[i]);
                        Rocket[i].Translate(Vector3.forward * Speed);
                        FireRocket[i].SetActive(true);
                    }
                    catch { }
            }

           
            }
        }
    }
}