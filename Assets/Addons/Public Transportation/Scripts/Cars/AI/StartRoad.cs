using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class StartRoad : MonoBehaviour
    {
        public Transform EndRoad;
        public string NameCar;
        private void Update()
        {
            var Source = GameObject.FindObjectsOfType<Car_AI>();
            int a;
            int b = Source.Length;
            for(a = 0; a < b; a++)
            {
                if(Source[a].LookAt.name == this.gameObject.name)
                {
                    NameCar = Source[a].name;
                }
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            try
            {
                GameObject.Find(NameCar).GetComponent<Car_AI>().LookAt = EndRoad;
            }
            catch 
            {
            }
        }
    }
}