using Assets.Public_Transportation.Scripts.Cars.AI;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.AI
{
    public class LightCar : EditorWindow
    {
        public GameObject Vehicle;
 
        static void DoIt()
        {
            GetWindow<LightCar>();
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "Vehicle"
            };
            new Class_For_All.AddOptions().AddOption(Name,this);
            var btn = GUILayout.Button("Create Light");
            if (btn)
            {
                var LightsAICar = new GameObject();
                LightsAICar.name = "Lights AI Car";
                LightsAICar.transform.SetParent(Vehicle.transform);
                var FrontLight = new GameObject();
                FrontLight.name = "Front Light";
                FrontLight.transform.SetParent(LightsAICar.transform);
                var BackLight = new GameObject();
                BackLight.name = "Back Light";
                BackLight.transform.SetParent(LightsAICar.transform);
                var Light1= new GameObject().AddComponent<Light>();
                Light1.name = "Light 1";
                Light1.transform.SetParent(FrontLight.transform);
                Light1.type = LightType.Rectangle;
                Light1.bounceIntensity = 50;
                var Light2 = new GameObject().AddComponent<Light>();
                Light2.name = "Light 2";
                Light2.transform.SetParent(FrontLight.transform);
                Light2.type = LightType.Rectangle;
                Light2.bounceIntensity = 50;
                var Light3 = new GameObject().AddComponent<Light>();
                Light3.name = "Light 3";
                Light3.transform.SetParent(BackLight.transform);
                Light3.type = LightType.Point;
                Light3.bounceIntensity = 3.978873F;
                var Light4 = new GameObject().AddComponent<Light>();
                Light4.name = "Light 4";
                Light4.transform.SetParent(BackLight.transform);
                Light4.type = LightType.Point;
                Light4.bounceIntensity = 3.978873F;
                Vehicle.AddComponent<Light_Car>()._LightCar=LightsAICar;
            }
        }
    }
}