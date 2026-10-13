using System.IO;
using UnityEngine;

namespace Assets.Scripts.Nitro
{
    public class Nitro : MonoBehaviour
    {
        [Header("Nitro Settings")]
        public Vector3[] PositionNitro;
        public Vector3[] RotationNitro;
        public Vector3[] ScaleNitro;

        [Header("Boost")]
        [Tooltip("Extra speed (units/second) while nitro is on. Used when the car has no Rigidbody.")]
        public float BoostSpeed = 15f;
        [Tooltip("Extra acceleration while nitro is on. Used when the car has a Rigidbody.")]
        public float BoostAcceleration = 12f;
        [Tooltip("Car to push forward. Leave empty to auto-find the object tagged CarPlayer.")]
        public Transform Car;

        [Header("Mat Nitro")]
        public Material MatNitro;

        [Header("Input")]
        public KeyCode NitroKey = KeyCode.LeftShift;
        [Tooltip("Optional text file holding a KeyCode name, e.g. LeftShift. Overrides NitroKey.")]
        public string ConfigKey;

        public bool RespawnNitro;          // true while nitro objects exist
        public GameObject[] _Nitro;
        public bool NitroFull;             // true = nitro is ready to use (set by HUD)

        KeyCode _activeKey;
        Rigidbody _carBody;

        /// <summary>True while the player is holding the nitro key. HUD uses this too.</summary>
        public bool IsNitroKeyHeld => Input.GetKey(_activeKey);

        void Awake()
        {
            ReloadKey();
            ResolveCar();
        }

        /// <summary>Call this again if the config file changes at runtime.</summary>
        public void ReloadKey()
        {
            _activeKey = NitroKey;

            if (string.IsNullOrWhiteSpace(ConfigKey) || !File.Exists(ConfigKey))
                return;

            // "left shift", "LeftShift", "leftshift\n" all end up as LeftShift
            string text = File.ReadAllText(ConfigKey).Trim().Replace(" ", "");

            if (System.Enum.TryParse(text, true, out KeyCode parsed) && parsed != KeyCode.None)
                _activeKey = parsed;
            else
                Debug.LogWarning($"Nitro: '{text}' in {ConfigKey} is not a valid KeyCode. Using {NitroKey}.");
        }

        void ResolveCar()
        {
            if (Car == null)
            {
                try
                {
                    var go = GameObject.FindWithTag("CarPlayer");
                    if (go != null) Car = go.transform;
                }
                catch (UnityException)
                {
                    Debug.LogWarning("Nitro: tag 'CarPlayer' is not defined in the Tag Manager. Using this object as the car.");
                }
            }

            if (Car == null) Car = transform;
            _carBody = Car.GetComponentInParent<Rigidbody>();
        }

        void Update()
        {
            bool wantNitro = NitroFull && IsNitroKeyHeld;

            if (wantNitro && !RespawnNitro)
                SpawnNitro();
            else if (!wantNitro && RespawnNitro)
                DestroyNitro();

            // Boost with no Rigidbody: move the transform every frame while nitro is on
            if (RespawnNitro && _carBody == null)
                try
                {
                    Car.Translate(Vector3.forward * BoostSpeed * Time.deltaTime);
                }
                catch { }
        }

        void FixedUpdate()
        {
            // Boost with a Rigidbody: push it every physics step while nitro is on
            if (RespawnNitro && _carBody != null)
                _carBody.AddForce(Car.forward * BoostAcceleration, ForceMode.Acceleration);
        }

        void OnDisable()
        {
            DestroyNitro();
        }

        void SpawnNitro()
        {
            int count = Mathf.Min(PositionNitro.Length,
                                  Mathf.Min(RotationNitro.Length, ScaleNitro.Length));
            _Nitro = new GameObject[count];

            for (int a = 0; a < count; a++)
            {
                var nitro = GameObject.CreatePrimitive(PrimitiveType.Plane);
                nitro.name = $"Nitro {a}";

                // Remove the collider so the flame doesn't push the car around
                Destroy(nitro.GetComponent<Collider>());

                nitro.transform.SetParent(transform, false);
                nitro.transform.localPosition = PositionNitro[a];
                nitro.transform.localRotation = Quaternion.Euler(RotationNitro[a]);
                nitro.transform.localScale = ScaleNitro[a];

                if (MatNitro != null)
                    nitro.GetComponent<MeshRenderer>().material = MatNitro;

                _Nitro[a] = nitro;
            }

            RespawnNitro = true;
        }

        void DestroyNitro()
        {
            if (_Nitro != null)
            {
                foreach (GameObject n in _Nitro)
                    if (n != null) Destroy(n);
            }
            _Nitro = null;
            RespawnNitro = false;
        }
    }
}