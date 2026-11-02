using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Assets.PublicTransportation.Scripts.Info;

namespace Assets.Scripts.Nitro
{
    public class FireNitro : MonoBehaviour
    {
        [Header("Flame prefab (needs child objects named Flames and Sparks)")]
        public GameObject Fire;

        [Header("One entry per flame - keep all three arrays the same length")]
        public Vector3[] Position;   // local to this object
        public Vector3[] Rotation;   // local euler angles
        public Vector3[] Scale;

        [Header("0 = nitro ON (Left Shift held), 1 = nitro OFF")]
        public Texture[] textures;

        Info GetInfo;
        bool customControls;     // controls file found -> default key is ignored (same as before)
        bool nitroOn;
        float nextFileCheck;
        readonly List<Material> materials = new List<Material>();

        private void Start()
        {
            if (Fire == null || textures == null || textures.Length < 2)
            {
                Debug.LogError("FireNitro: assign the Fire prefab and two textures in the Inspector.", this);
                enabled = false;
                return;
            }

            // Unity 2023+ / Unity 6: use FindFirstObjectByType<Info>() instead
            GetInfo = FindObjectOfType<Info>();
            if (GetInfo == null)
                Debug.LogWarning("FireNitro: no Info object found in the scene - using the default key.", this);

            SetData();
            ApplyTextures(false);
        }

        void SetData()
        {
            int count = Mathf.Min(Position.Length, Rotation.Length, Scale.Length);
            if (Position.Length != Rotation.Length || Position.Length != Scale.Length)
                Debug.LogWarning("FireNitro: Position, Rotation and Scale have different lengths - using the shortest.", this);

            for (int a = 0; a < count; a++)
            {
                GameObject obj = Instantiate(Fire, transform);   // child of this object
                obj.name = $"{Fire.name}_{a}";
                obj.transform.localPosition = Position[a];
                obj.transform.localRotation = Quaternion.Euler(Rotation[a]);
                obj.transform.localScale = Scale[a];

                // Find this flame's particle renderers once, instead of GameObject.Find every frame.
                foreach (Renderer r in obj.GetComponentsInChildren<Renderer>(true))
                {
                    string n = r.gameObject.name;
                    if (n == "Flames" || n == "Sparks")
                        materials.Add(r.material);   // r.material = this renderer's own copy
                }
            }

            if (materials.Count == 0)
                Debug.LogWarning("FireNitro: no renderers named Flames or Sparks found inside the Fire prefab.", this);
        }

        private void Update()
        {
            // Re-check the controls file about once a second instead of every frame.
            if (Time.unscaledTime >= nextFileCheck)
            {
                nextFileCheck = Time.unscaledTime + 1f;
                customControls = GetInfo != null && File.Exists(GetInfo.ControlsFilePath);
            }

            if (customControls) return;   // custom controls file present -> do nothing, same as the original

            bool pressed = Input.GetKey(KeyCode.LeftShift);
            if (pressed != nitroOn)
                ApplyTextures(pressed);
        }

        void ApplyTextures(bool on)
        {
            nitroOn = on;
            Texture tex = textures[on ? 0 : 1];
            foreach (Material m in materials)
                m.mainTexture = tex;
        }

        private void OnDestroy()
        {
            // Renderer.material creates copies, so clean them up.
            foreach (Material m in materials)
                if (m != null) Destroy(m);
        }
    }
}