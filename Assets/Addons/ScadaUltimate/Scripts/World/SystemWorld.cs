using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.World
{
    [RequireComponent(typeof(Time___Date))]
    public class SystemWorld : MonoBehaviour
    {
        public Time___Date System;
        public ObjectRespwanOnWorld worldRespwan;
        GameObject Light;
        public bool Respwan;

        float tickTimer;

        private void Start()
        {
            System = GetComponent<Time___Date>();
            worldRespwan = Object.FindFirstObjectByType<ObjectRespwanOnWorld>();

            if (worldRespwan == null)
            {
                Debug.LogError("SystemWorld: no ObjectRespwanOnWorld found in the scene.");
                enabled = false;
                return;
            }

            var graphics = Instantiate(worldRespwan.Graphics);
            graphics.name = worldRespwan.Graphics.name;
        }

        private void Update()
        {
            _System();
            World();
            Rotation();
        }

        void _System()
        {
            // advance one in-game second per real second, not per rendered frame
            tickTimer += Time.deltaTime;
            if (tickTimer < 1f) return;
            tickTimer -= 1f;

            System.Second += 1;
            if (System.Second < 60) return;
            System.Second = 0;
            System.Minute += 1;

            if (System.Minute < 60) return;
            System.Minute = 0;
            System.Hour += 1;

            if (System.Hour < 24) return;
            System.Hour = 0;
            System.Day += 1;

            if (System.Day < 31) return;
            System.Day = 1;
            System.Month += 1;

            if (System.Month < 12) return;
            System.Month = 0;
            System.Year += 1;

            if (System.Year >= 3000)
                Application.Quit();
        }

        void World()
        {
            var sceneObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);

            bool outOfBounds = false;
            foreach (var source in sceneObjects)
            {
                if (source.transform.position.y > 99999)
                {
                    outOfBounds = true;
                    break;
                }
            }

            if (outOfBounds)
            {
                if (!Respwan)
                {
                    var obj = Instantiate(worldRespwan.LightOutFormPlanet);
                    obj.name = worldRespwan.LightOutFormPlanet.name;
                    Light = (GameObject)obj;
                    Respwan = true;
                }
                return;
            }

            // day/night swap now runs once per frame, not once per scene object
            if (System.Hour > 18)
            {
                if (Respwan)
                {
                    Destroy(Light);
                    var obj = Instantiate(worldRespwan.Moon);
                    obj.name = worldRespwan.Moon.name;
                    Light = (GameObject)obj;
                    Respwan = false;
                }
            }
            else
            {
                if (!Respwan)
                {
                    Destroy(Light);
                    var obj = Instantiate(worldRespwan.Sun);
                    obj.name = worldRespwan.Sun.name;
                    Light = obj as GameObject;
                    Respwan = true;
                }
            }
        }

        void Rotation()
        {
            if (Light != null)
            {
                var angle = System.Hour * 360f / 24f;
                Light.transform.rotation = Quaternion.Euler(angle, 0, 0);
            }
        }
    }
}