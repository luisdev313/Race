using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class Road_Car : MonoBehaviour
    {
        public Vector3 StartRoad, EndRoad;
 
        private void Start()
        {
            CreateWayPoint();
        }
        private void OnDrawGizmos()
        {
          

            EndRoad = transform.position;
            Gizmos.color = Color.darkGreen;
            Gizmos.DrawLine( StartRoad, EndRoad);
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(StartRoad, 0.5f);
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(EndRoad, 0.5f);
        }
        void CreateWayPoint()
        {
            var StartWaypoint = new GameObject();
            StartWaypoint.name = $"{this.gameObject.name} Start";
            StartWaypoint.transform.position = StartRoad;
            var EndWaypoint = new GameObject();
            EndWaypoint.name = $"{this.gameObject.name} End";
            EndWaypoint.transform.position = EndRoad;
            StartWaypoint.AddComponent<SphereCollider>().isTrigger = true;
            StartWaypoint.AddComponent<StartRoad>().EndRoad = EndWaypoint.transform;
            EndWaypoint.AddComponent<SphereCollider>().isTrigger = true;
            var Sources = this.gameObject.name.Split(" ");
            int Op = int.Parse(Sources[2]) + 1;
            if(GameObject.Find($"{this.gameObject.name.Replace("1", Op.ToString())} Start") == true)
            {
                EndWaypoint.AddComponent<EndRoad>().NewStartRoad = GameObject.Find($"{this.gameObject.name.Replace("1", Op.ToString())} Start").transform;
            }

        }
    }
}
public class CarData
{
    public Vector3 StartRoad, EndRoad;
    public bool IsMoving;
    public string NameRoad;
}