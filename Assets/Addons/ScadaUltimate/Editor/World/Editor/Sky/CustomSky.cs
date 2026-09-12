using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Sky
{
    public class CustomSky : EditorWindow
    {
        public GUIStyle styleButton = new GUIStyle();
        public GUIStyle Title = new GUIStyle();
        public Material GetMaterial;
        public Texture2D Planet, Space;
        static float ver = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Sky/Custom Sky")]
        static void Window()
        {
            var GetWindow = EditorWindow.GetWindow<CustomSky>();
            GetWindow.title = $"Custom Sky Scada Ultimate Version{ver}";
        }
        private void OnGUI()
        {
            
            GUILayout.Label($"Custom Sky Version {ver}", Title);
            string[] Name = new string[] { "GetMaterial", "Planet", "Space" };
            Options(Name);
            Dergin();
            var Btn = GUILayout.Button("Create Custom Sky", styleButton);
            if (Btn)
            {
                Create();
            }
         
        }
        void Options(string[] name)
        {
            int a;
            int b = name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject serializedObject = new SerializedObject(this);
                SerializedProperty property = serializedObject.FindProperty(name[a]);
                EditorGUILayout.PropertyField(property, true);
                serializedObject.ApplyModifiedProperties();
            }
        }
         void Create()
        {
            GetMaterial.shader = Shader.Find("ScadaUltimate/World/Custom Sky");
            GetMaterial.SetTexture("_Texture_Planet", Planet);
            GetMaterial.SetTexture("_Texture_Space", Space);
        }

        void Dergin()
        {
            styleButton.normal.textColor = Color.white;
            styleButton.margin = new RectOffset(0, 0, 100, 0);
            styleButton.alignment = TextAnchor.MiddleCenter;
            styleButton.fontSize = 15;
            Title.normal.textColor = Color.yellow;
            Title.alignment = TextAnchor.MiddleCenter;
            styleButton.fontStyle = FontStyle.Bold;
            Title.fontSize = 20;
        }
    }
}