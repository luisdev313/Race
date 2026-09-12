using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat.AI
{
    [RequireComponent(typeof(Assets.Public_Transportation.Scripts.Boat.WavesBoat))]
    public class BoatAI : MonoBehaviour
    {
        public Transform Waypoint;
        [Range(1,100)]
        public float Speed=1;
        bool isMoving;
       
     
        private void Update()
        {
            FirstWaypoint();
            Move();
        }
        void Move()
        {
            transform.LookAt(Waypoint);
            transform.Translate(Vector3.forward * Speed * Time.deltaTime);
        }
        void FirstWaypoint()
        {
            var Source = GameObject.FindObjectsOfType<StartRoad>();
            int a;
            int b = Source.Length;
            for(a= 0; a < b; a++)
            {
                if(isMoving == false)
                {
                    if (Source[a].gameObject.name == "Start Road Boat 1 Waypoint")
                    {
                        Waypoint = Source[a].gameObject.transform;
                        isMoving = true;
                    }
                }
            }
           
        }
    }
}