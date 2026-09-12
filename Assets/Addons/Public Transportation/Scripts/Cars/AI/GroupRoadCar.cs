using System.Collections;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Cars.AI
{
    public class GroupRoadCar : MonoBehaviour
    {
        public Object[] RoadCar;
        
        public bool Respwan;
        bool IsRespwan;
        private void OnDrawGizmos()
        {
            if(Respwan == true)
            {
                if(IsRespwan == false)
                {
                    int a;
                    int b = RoadCar.Length;
                    for(a = 0; a < b; a++)
                    {
                        var obj = Instantiate(RoadCar[a]) as GameObject;
                        obj.name = RoadCar[a].name;
                    }
                 
                }
                IsRespwan = true;
            }
        }
    }
}