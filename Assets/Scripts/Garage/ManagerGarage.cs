using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Garage
{
    public class ManagerGarage : MonoBehaviour
    {
        public Object UIGarage;
        public GameObject Car;
        bool Respwan;
        // Update is called once per frame
        void Update()
        {
            try
            {
                Car = GameObject.FindWithTag("CarPlayer");
            }
            catch
            {
                Debug.LogWarning($"We Have Not Car on Scene");
            }
           
            transform.Rotate(Vector3.forward * Time.deltaTime * 100f);
        }
          void OnTriggerEnter(Collider other)
            {
                if(Respwan == false)
                {
                    Destroy(Car);
                    var obj = Instantiate(UIGarage) as GameObject;
                    obj.name = "UI Garage";
            
                Respwan = true;
                }
            
            }
    }
}