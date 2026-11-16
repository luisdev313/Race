using Assets.PublicTransportation.Scripts.Info;
using Assets.Scripts.Garage;
using UnityEngine;

namespace Assets.Scripts.CarBluePrint
{
    public class BluePrintCars : MonoBehaviour
    {
        [Header("Options Car")]
        public Mesh[] meshes;
        public Color32 colorsMesh;
        public Material[] materialsCar;
        public Color32 CarColor;
        public Object Car;
        public Sprite ImageCar;

        [Header("Options Car Performance")]
        public bool _RespwanCar;

        [Header("PERFORMANCE Car")]
        const float TopSpeedMax = 600f;
        const float AccelerationMax = 600f;
        const float BrakingMax = 600f;
        const float HandlingMax = 600f;

        [Range(0, 600)]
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
        [Header("Nitro Fire Settings")]
        public Vector3[] Position;
        public Vector3[] Rotation;
        public Vector3[] Scale;
        public GameObject Fire;
        public Object HUD;
        public Texture[] textures;

        // Runtime references, so a second RespwanCar() replaces the old car
        // instead of stacking cars and HUDs on top of each other.
        public GameObject spawnedCar;
        private GameObject spawnedHud;

        // Only touch the materials when the color actually changes.
        private Color32 lastAppliedColor;
        private bool colorApplied;
        public BluePrintHero blueHero;
        public Object CameraHud;
        private void Start()
        {
            SetPerformance();

            if (_RespwanCar)
            {
                RespwanCar();
                SetCameraHud();
            }
        }
        void SetCameraHud()
        {
            var objects = CameraHud as GameObject;
            var obj = Instantiate(objects) as GameObject;
            obj.name = objects.name;
            obj.transform.SetParent(spawnedCar.transform);
            obj.transform.localPosition = objects.transform.localPosition;
        }
        private void OnDrawGizmos()
        {
            ShowMesh();
        }

        void ShowMesh()
        {
            if (meshes == null) return;

            Gizmos.color = colorsMesh;
            for (int i = 0; i < meshes.Length; i++)
            {
                // An empty slot in the array makes Gizmos.DrawMesh throw every frame.
                if (meshes[i] == null) continue;
                Gizmos.DrawMesh(meshes[i], transform.position, transform.rotation, transform.localScale);
            }
        }

        public void RespwanCar()
        {
            // 'Car' is a plain UnityEngine.Object, so make sure it really is a prefab/GameObject.
            var carPrefab = Car as GameObject;
            var HeroPrefab = blueHero;
            Instantiate(HeroPrefab);
            if (carPrefab == null)
            {
                Debug.LogError($"[{name}] RespwanCar: 'Car' is empty or is not a GameObject/prefab.", this);
                return;
            }

            if (spawnedCar != null)
            {
                Destroy(spawnedCar);
                spawnedCar = null;
            }

            var garage = FindObjectOfType<ManagerGarage>();
            Transform spawnPoint = garage != null ? garage.transform : transform;

            var obj = Instantiate(carPrefab);

            // Keep the car inactive while it is being configured. AddComponent runs Awake()
            // immediately, so Nitro would otherwise start with empty position/rotation/scale arrays.
            obj.SetActive(false);

            obj.transform.position = spawnPoint.position;
            obj.transform.localScale = transform.localScale;
            obj.name = carPrefab.name;

            try
            {
                obj.tag = "CarPlayer";
            }
            catch (UnityException)
            {
                Debug.LogError("Tag 'CarPlayer' does not exist. Add it in Edit > Project Settings > Tags and Layers.", this);
            }

            var config = obj.GetComponent<Info>();
            if (config != null)
            {
                config.Speed = TopSpeed;
                config.BoostMultiplier = Acceleration;
            }
            else
            {
                Debug.LogWarning($"[{name}] RespwanCar: spawned car has no 'Info' component, speed was not applied.", this);
            }

            // Reuse the Nitro component if the prefab already has one, otherwise add it.
            var nitro = obj.GetComponent<Assets.Scripts.Nitro.Nitro>();
            if (nitro == null)
            {
                nitro = obj.AddComponent<Assets.Scripts.Nitro.Nitro>();
            }
            nitro.PositionNitro = PositionNitro;
            nitro.RotationNitro = RotationNitro;
            nitro.ScaleNitro = ScaleNitro;
            nitro.MatNitro = MatNitro;
            var Fire = obj.GetComponent<Assets.Scripts.Nitro.FireNitro>();
            if (Fire == null)
            {
                Fire = obj.AddComponent<Assets.Scripts.Nitro.FireNitro>();
            }
            Fire.Position = Position;
            Fire.Rotation = Rotation;
            Fire.Scale = Scale;
            Fire.Fire = this.Fire;
            Fire.textures = textures;

            if (spawnedHud == null)
            {
                var hudPrefab = HUD as GameObject;
                if (hudPrefab != null)
                {
                    spawnedHud = Instantiate(hudPrefab);
                    spawnedHud.name = hudPrefab.name;
                }
                else
                {
                    Debug.LogWarning($"[{name}] RespwanCar: 'HUD' is empty or is not a GameObject/prefab.", this);
                }
            }

            obj.SetActive(true);
            spawnedCar = obj;

        }
        public void DeleteScripts()
        {
            Destroy(this.gameObject);
        }
        private void Update()
        {
            ChangeColorCar();
        }

        void ChangeColorCar()
        {
            if (materialsCar == null) return;

            if (colorApplied && SameColor(CarColor, lastAppliedColor)) return;

            for (int i = 0; i < materialsCar.Length; i++)
            {
                if (materialsCar[i] == null) continue;
                materialsCar[i].color = CarColor;
            }

            lastAppliedColor = CarColor;
            colorApplied = true;
        }

        static bool SameColor(Color32 a, Color32 b)
        {
            return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
        }

        public void SetPerformance()
        {
            var source = FindObjectOfType<Assets.Scripts.Garage.ShopCar>();
            if (source == null)
            {
                Debug.Log("Not Found Shop Car");
                return;
            }

            source.TopSpeed = Mathf.Clamp01(TopSpeed / TopSpeedMax) * 100f;
            source.Acceleration = Mathf.Clamp01(Acceleration / AccelerationMax) * 0.1f;
            source.Handling = Mathf.Clamp01(Handling / HandlingMax) * 1f;
            source.Braking = Mathf.Clamp01(Braking / BrakingMax) * 90f;
            source.Price = PriceCar;
            source.A = A;
            source.B = B;
            source.C = C;
            source.D = D;
        }
    }
}