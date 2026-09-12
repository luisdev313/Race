using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Bike
{
    public class BikeMove : MonoBehaviour
    {
        info info;
        public GameObject[] Wheel;
        // Use this for initialization
        void Start()
        {
            info = GetComponent<info>();
            info.Key = new bool[info.keyCodes.Length];
            Wheel = info.Wheel;
        }

        // Update is called once per frame
        void Update()
        {
            Move();
            Fuel();
        }
        void Move()
        {
            if (info.Engine == true)
            {
                float ValueRotation = 0.5f;
                if (File.Exists(info.Path)) ;
                else
                {
                    info.Key[0] = Input.GetKey(info.keyCodes[0]);
                    info.Key[1] = Input.GetKey(info.keyCodes[1]);
                    info.Key[2] = Input.GetKey(info.keyCodes[2]);
                    info.Key[3] = Input.GetKey(info.keyCodes[3]);
                    if (info.Key[0])
                    {
                        transform.Translate(Vector3.forward * info.Speed);
                        int a;
                        int b = Wheel.Length;
                        for (a = 0; a < b; a++)
                        {
                            Wheel[a].transform.Rotate(Vector3.left * ValueRotation);
                        }
                    }
                    if (info.Key[1])
                    {
                        transform.Translate(Vector3.back * info.Speed);
                        int a;
                        int b = Wheel.Length;
                        for (a = 0; a < b; a++)
                        {
                            Wheel[a].transform.Rotate(Vector3.right * ValueRotation);
                        }
                    }
                    if (info.Key[2])
                    {
                        transform.Translate(Vector3.right * info.Speed);
                        transform.Rotate(Vector3.up * ValueRotation);
                    }
                    if (info.Key[3])
                    {
                        transform.Translate(Vector3.left * info.Speed);
                        transform.Rotate(Vector3.down * ValueRotation);
                    }
                }
            }
        }
        void Fuel()
        {
            if (info.Fuel > 0)
            {
                info.Fuel -= 1;
            }
            else
            {
                info.Engine = false;
            }
        }
    }
}