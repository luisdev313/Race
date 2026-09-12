using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class Light_Car : MonoBehaviour
    {
        public GameObject Sun;
        public GameObject _LightCar;
        private void Update()
        {
            GetLight();
        }
        void GetLight()
        {
            var Source = GameObject.FindObjectsOfType<Light>();
            int a;
            int b = Source.Length;
            for (a = 0; a < b; a++)
            {
                if (Source[a].type == LightType.Directional)
                {
                    Sun = Source[a].gameObject;
                }
            }
            LightCar();
        }
        void LightCar()
        {
            if (Sun.transform.transform.rotation.eulerAngles.x > 182 && Sun.transform.transform.rotation.eulerAngles.x < 360)
            {
                _LightCar.SetActive(true);
            }
            else
            {
                _LightCar.SetActive(false);
            }
        }
    }
}