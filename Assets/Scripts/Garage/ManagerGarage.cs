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
        
            transform.Rotate(Vector3.forward * Time.deltaTime * 100f);
        }
          void OnTriggerEnter(Collider other)
            {
                if(Respwan == false)
                {
                    var obj = Instantiate(UIGarage) as GameObject;
                    obj.name = "UI Garage";
                Car = GameObject.FindWithTag("CarPlayer");
                Respwan = true;
                }
            
            }
    }
}