using Assets.ScadaUltimate.Editor.World.Editor.Communication.Boat;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Physics
{
    public class Rain : EditorWindow
    {
        GUIStyle Title, Button;
        public Material[] materials;
        public Color32 ColorRain;
        public float DeleteValue;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Rain")]
        static void DoIt()
        {
            GetWindow<Rain>($"Rain Version {Version}");
        }
        private void OnGUI()
        {
            Title = new GUIStyle();
            Title.alignment = TextAnchor.MiddleCenter;
            Title.normal.textColor = Color.white;
            Title.fontSize = 20;
            Title.fontStyle = FontStyle.Bold;
            Button = new GUIStyle();
            Button.alignment = TextAnchor.MiddleCenter;
            Button.normal.textColor = Color.white;
            Button.fontSize = 15;
            Button.fontStyle = FontStyle.Bold;
            GUILayout.Label("Rain Scada Ultimate", Title);
            GetData();
            ShowItem();
            var btn = GUILayout.Button("Config Material", Button);
            if (btn)
            {
                GetMain();
            }
        }
        void GetData()
        {
            shader = Shader.Find("ScadaUltimate/World/Physics/Rain");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
               "materials", "ColorRain","DeleteValue"
            };
            Options(Name);
        }
        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject serialized = new SerializedObject(this);
                SerializedProperty property = serialized.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property, true);
                serialized.ApplyModifiedProperties();
            }
        }
        void GetMain()
        {
            SetDataMaterial();
        }
        void SetDataMaterial()
        {
            int a;
            int b = materials.Length;
            for (a = 0; a < b; a++)
            {
                try
                {
                    materials[a].shader = shader;
                    materials[a].SetColor("_Color", ColorRain);
                    materials[a].SetFloat("_Delete_Rain", DeleteValue);
                }
                catch
                {
                    var de = new Debug.ScadaUltimateDebug();
                    de.Message = "Texture Not Correct";
                    de.Show();
                }
            }
        }
    }
}