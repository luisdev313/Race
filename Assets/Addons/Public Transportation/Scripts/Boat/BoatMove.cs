using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat
{
    [RequireComponent (typeof(WavesBoat))]
    public class BoatMove : MonoBehaviour
    {
        InfoBoat infoBoat;
        private void Start()
        {
            GetData();

        }
        void GetData()
        {
            infoBoat = this.gameObject.GetComponent<InfoBoat>();
            infoBoat.KeyCode = new KeyCode[]
            {
                KeyCode.Z,
                KeyCode.S,
                KeyCode.Q,
                KeyCode.D
            };
            infoBoat.Key = new bool[infoBoat.KeyCode.Length];
        }
        private void Update()
        {
            Move();
        }
        void Move()
        {
            if (infoBoat.Engine == true)
            {
                if (infoBoat.Fuel <= 0)
                {
                    infoBoat.Engine = false;
                }
                else
                {
                    if (File.Exists(infoBoat.Path))
                    {
                        // Add your movement logic here
                    }
                    else
                    {
                        infoBoat.Fuel -= infoBoat.DeleteFuel;
                        infoBoat.Key[0] = Input.GetKey(infoBoat.KeyCode[0]);
                        infoBoat.Key[1] = Input.GetKey(infoBoat.KeyCode[1]);
                        infoBoat.Key[2] = Input.GetKey(infoBoat.KeyCode[2]);
                        infoBoat.Key[3] = Input.GetKey(infoBoat.KeyCode[3]);
                        if(infoBoat.Key[0])
                        {
                            transform.Translate(infoBoat.Move[0] * infoBoat.Speed * Time.deltaTime);
                        }
                        if (infoBoat.Key[1])
                        {
                            transform.Translate(infoBoat.Move[1] * infoBoat.Speed * Time.deltaTime);
                        }
                        if (infoBoat.Key[2])
                        {
                            transform.Rotate(infoBoat.Rotation[1] * infoBoat.Speed * Time.deltaTime);
                        }
                        if (infoBoat.Key[3])
                        {
                            transform.Rotate(infoBoat.Rotation[0] * infoBoat.Speed * Time.deltaTime);
                        }
                        
                    }
                }
            }
        }
    }
}