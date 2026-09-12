using Assets.ScadaUltimate.Scripts;
 
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.ScadaUltimate.Editor.World.Editor.Sun
{
    public class ScadaUltimateSunRotation : EditorWindow
    {
        public VolumeProfile volume;
        public UnityEngine.Object Sun,Moon;
        public float Speed;
        public string File;
        static float ver = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Sun/Sun Setup")]
        static void DoIt()
        {
            var GetWindow = EditorWindow.GetWindow<ScadaUltimateSunRotation>();
            GetWindow.title = $"Sun Setup Scada Ultimate Version{ver}";
        }
        private void OnGUI()
        {
            volume = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/ScadaUltimate/Profiles/Graphics.asset");
            Sun = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/ScadaUltimate/Prefab/Sun Light.prefab");
            Moon = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/ScadaUltimate/Prefab/MOON Light.prefab");
            string[] a = { "volume", "Sun", "Moon", "Speed" };
            Options(a);
            var css = new GUIStyle();
            css.fontStyle = FontStyle.Bold;
            css.fontSize = 18;
            css.alignment = TextAnchor.MiddleCenter;
            css.normal.textColor = Color.white;
            var btnJson = GUILayout.Button("Save Data Json", css);
            if (btnJson)
            {
                SaveDataJson();
            }
            var btn = GUILayout.Button("Create Sun", css);
            if (btn)
            {
                CreateSun();
            }
        }
        void SaveDataJson()
        {
            var folder = new System.Windows.Forms.FolderBrowserDialog();
            if(folder.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                File = $@"{folder.SelectedPath}\ScadaUltimateJson."+Application.productName;
            }
        }
        void CreateSun()
        {
            var Suns = new GameObject();
            Suns.name = "Scada Ultimate Config";
            var Script = Suns.AddComponent<RotationSun>();
            Script.SpeedRotation = Speed;
            Script.Monday = true;
            Script.Sun = Sun;
            Script.Moon = Moon;
            Script.Volume = volume;
            Script.Files = File;
        }
        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for(a = 0; a < b; a++)
            {
                SerializedObject serializedObject = new SerializedObject(this);
                SerializedProperty serializedProperty = serializedObject.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(serializedProperty,true);
                serializedObject.ApplyModifiedProperties();
            }
        }
    }
}