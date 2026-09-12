using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat.AI
{
    public class EndRoad : MonoBehaviour
    {
       public Transform NewStartWaypoint;
       public string NameBoat;
        private void Start()
        {
            SetNewWaypoint();
        }
        private void Update()
        {
            GetName();
        }
        void GetName()
        {
            var Source = GameObject.FindObjectsOfType<BoatAI>();
            int a;
            int b = Source.Length;
            for(a= 0; a < b; a++)
            {
                if (Source[a].Waypoint.name == this.gameObject.name)
                {
                    NameBoat = Source[a].gameObject.name;
                }
            }
        }
        void SetNewWaypoint()
        {
            try
            {
                var Text = "Start Road Boat 1 Waypoint".Split(" ");
                var Op = int.Parse(Text[3]) + 1;
                var Result = "Start Road Boat 1 Waypoint".Replace(Text[3], Op.ToString());
                var Source= GameObject.Find(Result);
                NewStartWaypoint = Source.transform;
            }
            catch
            {

            }
        }
    }
}