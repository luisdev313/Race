using Assets.PublicTransportation.Scripts.Cars;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle
{
    public class LightVehicle : EditorWindow
    {
        public GameObject Vehicle;
        static void DoIt()
        {
           GetWindow<LightVehicle>("Light Vehicle");
        }
        struct Table
        {
            public LightType Type;
            public float intensity;
        }
        struct Table2
        {
            public LightType Type;
            public float intensity;
            public Color32 color;
        }
        private void OnGUI()
        {
            string[] Name = new string[] { "Vehicle" };
            new Class_For_All.AddOptions().AddOption(Name, this);
            var btn = GUILayout.Button("Create Light Vehicle");
            if (btn)
            {
                //Table Front Light
                var TableFrontLight = new Table();
                TableFrontLight.Type  = LightType.Rectangle;
                TableFrontLight.intensity = 60.64932f;
                //Table Rear Light
                var TableRearLight = new Table2();
                TableRearLight.Type = LightType.Rectangle;
                TableRearLight.intensity = 60.64932F;
                TableRearLight.color = new Color32(255, 0, 0, 255);
                var Light = new GameObject();
                Light.name = "Light Vehicle";
                Light.transform.SetParent(Vehicle.transform);
                Light.transform.localPosition = Vector3.zero;
                var FrontLight = new GameObject();
                FrontLight.name = "Front Light";
                FrontLight.transform.SetParent(Light.transform);
                var RearLight = new GameObject();
                RearLight.name = "Rear Light";
                RearLight.transform.SetParent(Light.transform);
                RearLight.transform.localPosition = new Vector3(0, 0, -0.0198f);
                var LightFront1= new GameObject();
                LightFront1.name = "Light Front 1";
                //Light Front 1
                var LightScriptFront1 = LightFront1.AddComponent<Light>();
                LightScriptFront1.type = TableFrontLight.Type;
                LightScriptFront1.intensity = TableFrontLight.intensity;
                LightFront1.transform.SetParent(FrontLight.transform);
                //Light Front 2
                var LightFront2 = new GameObject();
                LightFront2.name = "Light Front 2";
                var LightScriptFront2 = LightFront2.AddComponent<Light>();
                LightScriptFront2.type = TableFrontLight.Type;
                LightScriptFront2.intensity = TableFrontLight.intensity;
                LightFront2.transform.SetParent(FrontLight.transform);
                //Light Rear 1
                var LightRear1 = new GameObject();
                LightRear1.name = "Light Rear 1";
                //Light Rear 1
                var LightScriptRear1 = LightRear1.AddComponent<Light>();
                LightScriptRear1.type = TableRearLight.Type;
                LightScriptRear1.intensity = TableRearLight.intensity;
                LightScriptRear1.color = TableRearLight.color;
                LightRear1.transform.SetParent(RearLight.transform);
                //Light Rear 2
                var LightRear2 = new GameObject();
                LightRear2.name = "Light Rear 2";
                var LightScriptRear2 = LightRear2.AddComponent<Light>();
                LightScriptRear2.type = TableRearLight.Type;
                LightScriptRear2.intensity = TableRearLight.intensity; 
                LightScriptRear2.color =  TableRearLight.color;
                LightRear2.transform.SetParent(RearLight.transform);
                Vehicle.AddComponent<LightCarPlayer>().Light = Light;
            }
        }
    }
}