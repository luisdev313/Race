using TreeEditor;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World
{
    public class WorldSetup : EditorWindow
    {
        public GUIStyle styleButton = new GUIStyle();
        public GUIStyle Title = new GUIStyle();
        static float ver=0.1f;
        [MenuItem("Engine/Scada Ultimate/World/World Setup")]
        static void Window()
        {
            var GetWindow = EditorWindow.GetWindow<WorldSetup>();
            GetWindow.title = $"World Setup Scada Ultimate Version{ver}";
        }
        private void OnGUI()
        {
            GUILayout.Label($"World Setup Version {ver}", Title);
            Dergin();
           var Btn= GUILayout.Button("Create World", styleButton);
            var Btn2 = GUILayout.Button("Enabled Mode Dev", styleButton);
            if (Btn)
            {
                Create();
            }
            if (Btn2)
            {
                ModeDev();

            }
        }
        private void Create()
        {
          var Camera= (UnityEngine.GameObject)Instantiate(AssetDatabase.LoadAssetAtPath<Object>("Assets/Addons/ScadaUltimate/Prefab/Camera.Prefab"));
            Camera.name = "Camera";
            var Graphics = (GameObject)Instantiate(AssetDatabase.LoadAssetAtPath<Object>("Assets/Addons/ScadaUltimate/Prefab/Graphics.Prefab"));
            Graphics.name = "Graphics";
            var SunLight = (GameObject)Instantiate(AssetDatabase.LoadAssetAtPath<Object>("Assets/Addons/ScadaUltimate/Prefab/Sun Light.Prefab"));
            SunLight.name = "Sun Light";
        }
        private void ModeDev()
        {
            var Camera = (GameObject)Instantiate(AssetDatabase.LoadAssetAtPath<Object>("Assets/Addons/ScadaUltimate/Prefab/Camera.Prefab"));
            Camera.name = "Camera";
            var Graphics = (GameObject)Instantiate(AssetDatabase.LoadAssetAtPath<Object>("Assets/Addons/ScadaUltimate/Prefab/Dev.Prefab"));
            Graphics.name = "Mode Dev";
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