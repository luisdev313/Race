using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class CarSetup : EditorWindow
    {
        [Header("Options Car")]
        public Mesh[] meshes;
        public Color32[] colorsMesh;
        public Material[] materialsCar;
        public Color32 CarColor;
        public Object Car;
        public Sprite ImageCar;
        [Header("Nitro Settings")]
        public Vector3[] PositionNitro;
        public Vector3[] RotationNitro;
        public Vector3[] ScaleNitro;
        public Material MatNitro;
        public Object HUD;
        [MenuItem("Engine/Car Setup")]
        static void DoIt()
        {
            GetWindow<CarSetup>("Car Setup");
        }
        private void OnGUI()
        {
            MatNitro= AssetDatabase.LoadAssetAtPath<Material>("Assets/Library/Media/Hud/Mat/Nitro.mat");
            HUD = AssetDatabase.LoadAssetAtPath<Object>("Assets/Library/Respwan/UI/UI HUD.prefab");
            string[] Name = new string[] { "meshes", "colorsMesh", "materialsCar", "CarColor", "Car", "ImageCar", "PositionNitro", "RotationNitro", "ScaleNitro" };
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