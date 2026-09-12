using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat.AI
{
    public class StartRoad : MonoBehaviour
    {
        public Transform EndWaypoint;
        public string NameBoat;
        private void Update()
        {
            GetName();
        }
        void GetName()
        {
            var Source = GameObject.FindObjectsOfType<BoatAI>();
            int a;
            int b = Source.Length;
            for (a = 0; a < b; a++)
            {
                if (Source[a].GetComponent<BoatAI>().Waypoint.name == this.gameObject.name)
                {
                    NameBoat = Source[a].gameObject.name;
                }
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            Detected();
        }
        private void OnTriggerStay(Collider other)
        {
            Detected();
        }
        void Detected()
        {
            try
            {
                var Source = GameObject.Find(NameBoat);
                Source.GetComponent<BoatAI>().Waypoint = EndWaypoint;
            }
            catch
            {

            }
        }
    }
}