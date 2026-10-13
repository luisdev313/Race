
using Assets.PublicTransportation.Scripts.Info;
using Assets.Scripts.Garage;
using System.Collections;
 
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.CarBluePrint
{
    public class BluePrintCars : MonoBehaviour
    {
        [Header("Options Car")]
        public Mesh[] meshes;
        public Color32[] colorsMesh;
        public Material[] materialsCar;
        public Color32 CarColor;
        public Object Car;
        public Sprite ImageCar;
        [Header("Options Car Performance")]
        public bool _RespwanCar;
        [Header("PERFORMANCE Car")]
          float TopSpeedMax = 600;
          float AccelerationMax = 600;
          float BrakingMax = 600;
          float HandlingMax = 600;
 
         [Range(0,600)]
        public float TopSpeed;
        [Range(0, 600)]
        public float Acceleration;
        [Range(0, 600)]
        public float Braking;
        [Range(0, 600)]
        public float Handling;
        [Range(1000, 9000000)]
        public float PriceCar;
        [Header("Class Car")]
        public bool A;
        public bool B;
        public bool C;
        public bool D;
        [Header("Nitro Settings")]
        public Vector3[] PositionNitro;
        public Vector3[] RotationNitro;
        public Vector3[] ScaleNitro;
        public Material MatNitro;
        public Object HUD;
        private void Start()
        {
            SetPerformance();
            if (_RespwanCar == true)
            {
                RespwanCar();
            }
        }
        private void OnDrawGizmos()
        {
            GenaratorCar();
        }
        void GenaratorCar()
        {
            int a;
            int b = meshes.Length;
            colorsMesh = new Color32[b];    
            for (a = 0; a < b; a++)
            {
 
                colorsMesh[a] = Color.darkRed;
            }
            ShowMesh();
        }
        void ShowMesh()
        {
            int a;
            int b = meshes.Length;
            int c;
            int d = colorsMesh.Length;
            for(a = 0; a < b; a++)
            {
                for (c = 0; c < d; c++)
                {
                   Gizmos.color = colorsMesh[c];
                   Gizmos.DrawMesh(meshes[a], transform.position, transform.rotation,transform.localScale);
                }
            }
        }
        public void RespwanCar()
        {
            var obj = (GameObject)Instantiate(Car);
            try
            {
                var Garage = GameObject.FindObjectOfType<ManagerGarage>().gameObject;
                obj.transform.position = Garage.transform.position;
            }
            catch 
            {
                obj.transform.position = transform.position;
            }
     
        
            var ConfigCar =obj.GetComponent<Info>();
            ConfigCar.Speed = TopSpeed;
            ConfigCar.BoostMultiplier = Acceleration;
            obj.transform.localScale = transform.localScale;
            obj.name = Car.name;
            obj.tag = "CarPlayer";
            var Scripts = obj.AddComponent<Assets.Scripts.Nitro.Nitro>();
            Scripts.PositionNitro = PositionNitro;
            Scripts.RotationNitro = RotationNitro;
            Scripts.ScaleNitro = ScaleNitro;
            Scripts.MatNitro = MatNitro;
            var Hud = Instantiate(HUD) as GameObject;
            Hud.name = HUD.name;
    
        }
        private void Update()
        {
            ChangeColorCar();
        }
        void ChangeColorCar()
        {
            int a;
            int b = materialsCar.Length;
            for (a = 0; a < b; a++)
            {
                materialsCar[a].color = CarColor;
            }
        }
        public void SetPerformance()
        {
            try
            {
                var Source = GameObject.FindObjectOfType<Assets.Scripts.Garage.ShopCar>();
                var TopSpeed = Mathf.Clamp01(this.TopSpeed / this.TopSpeedMax) * 100;
                var Acceleration = Mathf.Clamp01(this.Acceleration / this.AccelerationMax) * 0.1f;
                var Handling = Mathf.Clamp01(this.Handling / this.HandlingMax) * 1;
                var Braking = Mathf.Clamp01(this.Braking / this.BrakingMax) * 90;
                Source.TopSpeed = TopSpeed;
                Source.Acceleration = Acceleration;
                Source.Handling = Handling;
                Source.Braking = Braking;
                Source.Price = PriceCar;
                Source.A = A;
                Source.B = B;
                Source.C = C;
                Source.D = D;
            }
            catch
            {
                Debug.Log($"Not Found Shop Car");
            }
        }
     
    }
}