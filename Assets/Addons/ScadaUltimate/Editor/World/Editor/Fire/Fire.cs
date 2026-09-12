using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Fire
{
    public class Fire : EditorWindow
    {
        GUIStyle Title, Button;
        public Material[] materials;
        public Texture[] MainTex;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Fire")]
        static void DoIt()
        {
            GetWindow<Fire>($"Fire Version {Version}");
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
            GUILayout.Label("Fire Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/World/physics/Fire");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
              "materials"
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
            int a;
            int b = materials.Length;
            MainTex = new Texture[b];
            for (a = 0; a < b; a++)
            {
                try
                {
                    MainTex[a] = materials[a].mainTexture;
                }
                catch
                {
                    var de = new Debug.ScadaUltimateDebug();
                    de.Message = "Main Texture Is Null or Empty";
                    de.Show();
                }
            }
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
                    materials[a].SetTexture("_Main_Texture", MainTex[a]);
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