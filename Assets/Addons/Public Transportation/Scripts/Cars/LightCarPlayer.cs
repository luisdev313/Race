using System.Collections;
using UnityEngine;
using Assets.PublicTransportation.Scripts;
namespace Assets.PublicTransportation.Scripts.Cars
{
    public class LightCarPlayer : MonoBehaviour
    {
        public Info.Info CarInfo;
        public GameObject Light;
        // Use this for initialization
        void Start()
        {
            CarInfo = GetComponent<Assets.PublicTransportation.Scripts.Info.Info>();
        }

        // Update is called once per frame
        void Update()
        {
            if(CarInfo.LightsOn == true)
            {
                Light.SetActive(true);
            }
            else
            {
                Light.SetActive(false);
            }
        }
    }
}