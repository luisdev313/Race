using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.AirPlane
{
    public class DetectRocket : MonoBehaviour
    {
        public RocketPlane rocket;

        private void Start()
        {
            rocket = GameObject.FindObjectOfType<RocketPlane>();
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("Trigger Enter");
            DestroyAllRockets();
        }

        private void OnTriggerStay(Collider other)
        {
            Debug.Log("Trigger Stay");
            DestroyAllRockets();
        }

        private void DestroyAllRockets()
        {
            try
            {
                if (rocket == null || rocket.Rocket == null) return;

                for (int a = 0; a < rocket.Rocket.Length; a++)
                {
                    if (rocket.Rocket[a] != null)
                    {
                        Destroy(rocket.Rocket[a].gameObject); // ← Key fix
                    }
                }
            }
            catch { }
            
        }
    }
}