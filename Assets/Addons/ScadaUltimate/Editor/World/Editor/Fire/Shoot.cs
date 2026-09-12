using Assets.ScadaUltimate.Scripts.BluePrint;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Fire
{
    public class Shoot : EditorWindow
    {
        public GameObject ShootObject;
        public Shader ShootShader;
        public bool IsGlass;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Shoot")]
        static void Window()
        {
            GetWindow<Shoot>();
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "ShootObject",
                "ShootShader",
                "IsGlass"
            };
            Options(Name);
            ShootShader = Shader.Find("ScadaUltimate/World/physics/Shoot");
            var btn = GUILayout.Button("Create Shoot");
            if (btn)
            {
              var a=  ShootObject.AddComponent<ShootBlueprint>();
                a.ShootShader = ShootShader;
                a.IsGlass = IsGlass;
            }
        }
        void Options(string[] Name)
        {
            int a, b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property, true);
                @object.ApplyModifiedProperties();
            }
        }
    }
}