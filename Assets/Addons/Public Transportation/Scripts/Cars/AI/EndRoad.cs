using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class EndRoad : MonoBehaviour
    {

        public Transform NewStartRoad;
        public string NameCar;
        private void Update()
        {
            var Source = GameObject.FindObjectsOfType<Car_AI>();
            int a;
            int b = Source.Length;
            for (a = 0; a < b; a++)
            {
                if (Source[a].LookAt.name == this.gameObject.name)
                {
                    NameCar = Source[a].name;
                }
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            var Car = GameObject.Find(NameCar);
            var AICar = Car.GetComponent<Car_AI>();
            if (AICar.IsMove == false) ;
            else
            {
                AICar.LookAt = NewStartRoad;
            }
            AICar.LightTrafficManager();
        }
        private void OnTriggerStay(Collider other)
        {
            var Car = GameObject.Find(NameCar);
            var AICar = Car.GetComponent<Car_AI>();
            AICar.LightTrafficManager();
        }
    }
}