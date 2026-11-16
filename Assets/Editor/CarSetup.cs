using Assets.Scripts.CarBluePrint;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

namespace Assets.Editor
{
    public class CarSetup : EditorWindow
    {
        [Header("Options Car")]
        public Mesh[] meshes;
        public Color32 colorsMesh;
        public Material[] materialsCar;
        public Color32 CarColor;
        public Object Car;
        public Sprite ImageCar;
        [Header("Nitro Settings")]
        public Vector3[] PositionNitro;
        public Vector3[] RotationNitro;
        public Vector3[] ScaleNitro;
        public Vector3[] Position;
        public Vector3[] Rotation;
        public Vector3[] Scale;
        public GameObject Fire;
        public Texture[] textures;
        public Material MatNitro;
        public Object HUD;
        public BluePrintHero blueHero;
        public Object CameraHud;
        [MenuItem("Engine/Car Setup")]
        static void DoIt()
        {
            GetWindow<CarSetup>("Car Setup");
        }
        private void OnGUI()
        {
            MatNitro= AssetDatabase.LoadAssetAtPath<Material>("Assets/Library/Media/Hud/Mat/Nitro.mat");
            HUD = AssetDatabase.LoadAssetAtPath<Object>("Assets/Library/Respwan/UI/UI HUD.prefab");
            Fire = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Library/Media/SmokeCar/Prefab/Nitro Fire.prefab");
            CameraHud = AssetDatabase.LoadAssetAtPath<Object>("Assets/Library/Respwan/cam/Camera.prefab");
            textures = new Texture[]
            {
                AssetDatabase.LoadAssetAtPath<Texture>("Assets/Library/Media/SmokeCar/Texture/Nitro.png"),
                AssetDatabase.LoadAssetAtPath<Texture>("Assets/Library/Media/SmokeCar/Texture/Normal.png")
        };
            string[] Name = new string[] { "meshes", "colorsMesh", "materialsCar", "CarColor", "Car", "ImageCar", "PositionNitro", "RotationNitro", "ScaleNitro", "Position", "Rotation", "Scale", "blueHero" };
            Options(Name);
            var btn = GUILayout.Button("Respawn Car");
            if (btn)
            {
                var Items = new GameObject().AddComponent<Assets.Scripts.CarBluePrint.BluePrintCars>();
                Items.name = ImageCar.name;
                Items.meshes = meshes;
                Items.colorsMesh = colorsMesh;
                Items.materialsCar = materialsCar;
                Items.CarColor = CarColor;
                Items.Car = Car;
                Items.ImageCar = ImageCar;
                Items.PositionNitro = PositionNitro;
                Items.RotationNitro = RotationNitro;
                Items.ScaleNitro = ScaleNitro;
                Items.MatNitro = MatNitro;
                Items.HUD = HUD;
                Items.Position = Position;
                Items.Rotation = Rotation;
                Items.Scale = Scale;
                Items.Fire = this.Fire;
                Items.textures = textures;
                Items.blueHero = blueHero;
                Items.CameraHud = CameraHud;
            }
        }
        void Options(string[] Name)
        {
            foreach(var Item in Name)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Item);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}