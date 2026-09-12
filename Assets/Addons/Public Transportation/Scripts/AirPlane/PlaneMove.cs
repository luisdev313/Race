using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    [RequireComponent(typeof(Info))]
    public class PlaneMove : MonoBehaviour
    {
        public Info info;
        bool Flying;
        public float Times;
        public bool Forward, Back;
        private void Start()
        {
            info = this.gameObject.GetComponent<Info>();
        }
        private void Update()
        {
            if(info.Engine == true)
            {
                if (Flying == false)
                {
                    MovePlaneEarth();
                }
                if (Flying == true)
                {
                    MovePlane();
                }
            }
            StartEngine();
            Fuel();
        }
        void StartEngine()
        {
            if (File.Exists(info.Path)) ;
            else
            {
                info.Key[5] = Input.GetKey(info.KeyCode[5]);
                if (info.Key[5])
                {
                    if (info.Engine == false)
                    {
                        info.Engine = true;
                    }
                    else
                    {
                        if(info.Engine == true)
                        {
                            info.Engine = false;
                        }
                    }
                }
               
            }
        }
        private void OnCollisionEnter(Collision collision)
        {
            Flying = false;
        }
        private void OnCollisionExit(Collision collision)
        {
            Flying = true;
        }
        void MovePlaneEarth()
        {
            if (File.Exists(info.Path))
            {

            }
            else
            {
                info.Key[0] = Input.GetKey(info.KeyCode[0]);
                info.Key[1] = Input.GetKey(info.KeyCode[1]);
                info.Key[2] = Input.GetKey(info.KeyCode[2]);
                info.Key[3] = Input.GetKey(info.KeyCode[3]);
                info.Key[4] = Input.GetKey(info.KeyCode[4]);
                if (info.Key[0])
                {
                    transform.Translate(Vector3.forward *Time.deltaTime* info.Speed);
                }
                if (info.Key[1])
                {
                    transform.Translate(Vector3.back * Time.deltaTime * info.Speed);
                }
                if (info.Key[2])
                {
                    transform.Rotate(Vector3.up * Time.deltaTime * info.Speed);
                }
                if (info.Key[3])
                {
                    transform.Rotate(Vector3.down * Time.deltaTime * info.Speed);
                }
                if (info.Key[4])
                {
                    transform.Rotate(Vector3.left * Time.deltaTime * info.Speed);
                }
            }
        }
        void MovePlane()
        {
            if (File.Exists(info.Path)) return;

            info.Key[0] = Input.GetKey(info.KeyCode[0]);
            info.Key[1] = Input.GetKey(info.KeyCode[1]);
            info.Key[2] = Input.GetKey(info.KeyCode[2]);
            info.Key[3] = Input.GetKey(info.KeyCode[3]);
            info.Key[4] = Input.GetKey(info.KeyCode[4]);

            if (info.Key[0])
            {
                Forward = true;
                Back = false;
                Times+= 0.001F; // ramp up 
                transform.Translate(Vector3.forward * Time.deltaTime * info.Speed * Times);
            }
            else if (info.Key[1])
            {
                Forward = false;
                Back = true;
                Times -= 0.001F; // ramp up
                transform.Translate(Vector3.back * Time.deltaTime * info.Speed * Times);
            }
            else
            {
                Times = Mathf.Clamp01(Times - Time.deltaTime * 1.5f); // decay
            }

            if (info.Key[2])
            {
                transform.Rotate(Vector3.back * Time.deltaTime * info.Speed);
                transform.Rotate(Vector3.up * Time.deltaTime * info.Speed);
            }
            if (info.Key[3])
            {
                transform.Rotate(Vector3.forward * Time.deltaTime * info.Speed);
                transform.Rotate(Vector3.down * Time.deltaTime * info.Speed);
            }
            if (info.Key[4])
            {
                transform.Rotate(Vector3.left * Time.deltaTime * info.Speed);
            }

            MoveTime(); // movement is ONLY handled here now
        }

        void MoveTime()
        {
            if (Times > 0f)
            {
                if (Forward==true)
                    transform.Translate(Vector3.forward * Time.deltaTime * info.Speed * Times);
                else if (Back==true)
                    transform.Translate(Vector3.back * Time.deltaTime * info.Speed * Times);
            }

       
        }
        void Fuel()
        {
            if(info.Engine == true)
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
    }