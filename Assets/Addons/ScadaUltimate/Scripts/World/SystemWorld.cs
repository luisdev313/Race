 
using UnityEngine;
namespace Assets.ScadaUltimate.Scripts.World
{
    [RequireComponent (typeof(Time___Date))]
    public class SystemWorld:MonoBehaviour
    {
        public Time___Date System;
        public ObjectRespwanOnWorld worldRespwan;
        GameObject Light;
        bool Respwan;
        private void Start()
        {
            System = GameObject.FindObjectOfType <Time___Date>();
            worldRespwan = GameObject.FindObjectOfType<ObjectRespwanOnWorld>();
            var Graphics = Instantiate(worldRespwan.Graphics) as GameObject;
            Graphics.name = worldRespwan.Graphics.name;
        }
        private void Update()
        {
            _System();
            World();
            Rotation();
        }
        void _System()
        {
            if (System.Second == 60 || System.Second > 60)
            {
                if (System.Minute == 60 || System.Minute > 60)
                {
                    if (System.Hour == 24 || System.Second > 24)
                    {
                        if (System.Day == 31 || System.Second > 31)
                        {
                            if (System.Month == 12 || System.Month > 12)
                            {
                                if (System.Year == 3000 || System.Second > 3000)
                                {
                                    Application.Quit();
                                }
                                else
                                {
                                    System.Month = 0;
                                    System.Year += 1;
                                }
                            }
                            else
                            {
                                System.Day = 1;
                                System.Month += 1;
                            }
                        }
                        else
                        {
                            System.Hour = 0;
                            System.Day += 1;
                        }
                    }
                    else
                    {
                        System.Minute = 0;
                        System.Hour += 1;
                    }
                }
                else
                {
                    System.Second = 0;
                    System.Minute += 1;
                }
            }
            else
            {
                System.Second += 1;
            }
        }
        void World()
        {
 
            var SourceItem = GameObject.FindObjectsOfType<GameObject>();
            foreach(var Source  in SourceItem)
            {
                if (Source.transform.position.y > 99999)
                {
                    if (Respwan == false)
                    {
                        var obj = Instantiate(worldRespwan.LightOutFormPlanet) as GameObject;
                        obj.name = worldRespwan.LightOutFormPlanet.name;
                        Light = obj;
                        Respwan = true;
                    }
                }
                else
                {
                    if (System.Hour > 18)
                    {
                        if (Respwan == true)
                        {
                            Destroy(Light);
                            var obj = Instantiate(worldRespwan.Moon) as GameObject;
                            obj.name = worldRespwan.Moon.name;
                            Light = obj;
                            Respwan = false;
                        }
                    }
                    else
                    {
                        if (Respwan == false)
                        {
                            Destroy(Light);
                            var obj = Instantiate(worldRespwan.Sun) as GameObject;
                            obj.name = worldRespwan.Sun.name;
                            Light = obj;
                            Respwan = true;
                        }
                        else
                        {
                            if (Respwan == true)
                            {
                                Destroy(Light);
                                Respwan = false;
                            }
                        }
                    }
                }
            }
          
       
           
        }
        void Rotation()
        {
            if(Light != null)
            {
                var op = System.Hour * 360 / 24;
                Light.transform.rotation = Quaternion.Euler(op, 0, 0);
            }
        }
    }
}
