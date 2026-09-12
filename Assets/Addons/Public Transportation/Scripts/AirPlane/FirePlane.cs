using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    public class FirePlane : MonoBehaviour
    {
        public GameObject[] Fire;
        Info Info;
        private void Start()
        {
            Info = GetComponent<Info>();
        }
        private void Update()
        {
            if (Info.Engine == true)
            {
                int a;
                int b = Fire.Length;
                for (a = 0; a < b; a++)
                {
                    Fire[a].SetActive(true);
                }
            }
            else
            {
                int a;
                int b = Fire.Length;
                for (a = 0; a < b; a++)
                {
                    Fire[a].SetActive(false);
                }
            }
        }
    }
}