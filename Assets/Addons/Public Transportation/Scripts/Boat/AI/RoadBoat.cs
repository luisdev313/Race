using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Boat.AI
{
    public class RoadBoat : MonoBehaviour
    {
        public Vector3 StartBoatRoad, EndBoatRoad;
        private void Start()
        {
            WaypointCreate();
        }
        void GetPositionStart()
        {
            EndBoatRoad = transform.position;
        }
        private void OnDrawGizmos()
        {
            GetPositionStart();
            Gizmos.color = Color.green;
            Gizmos.DrawLine(StartBoatRoad, EndBoatRoad);
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(StartBoatRoad, 1);
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(EndBoatRoad, 1);
        }
        void WaypointCreate()
        {
            var waypointStart = new GameObject($"Start {this.gameObject.name} Waypoint");
            waypointStart.transform.position = StartBoatRoad;
            var ScriptWaypointStart = waypointStart.AddComponent<SphereCollider>();
            ScriptWaypointStart.isTrigger = true;
            var waypointEnd = new GameObject($"End {this.gameObject.name} Waypoint");
            waypointEnd.transform.position = EndBoatRoad;
            var ScriptWaypointEnd = waypointEnd.AddComponent<SphereCollider>();
            ScriptWaypointEnd.isTrigger = true;
            waypointStart.AddComponent<StartRoad>().EndWaypoint = waypointEnd.transform;
            var ScriptWaypointEndRoad = waypointEnd.AddComponent<EndRoad>();

        }
    }
}