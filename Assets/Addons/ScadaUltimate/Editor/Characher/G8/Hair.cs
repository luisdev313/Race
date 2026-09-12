using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.Characher.G8
{
    public class Hair : EditorWindow
    {
        GUIStyle Title, Button;
        public GameObject _HairCharacher;
        public Material[] materials;
        public Color32 ColorHair;
        public bool CustomColor;
        public Texture[] MainTex;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/Characher/G8/Hair/Hair")]
        static void DoIt()
        {
            GetWindow<Hair>($"Hair Version {Version}");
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
            GUILayout.Label("Hair Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/G8/Hair/Hair");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
               "_HairCharacher","materials","CustomColor","ColorHair"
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
                    materials[a].SetTexture("_Normal_Map", Resources.Load<Texture>($"{_HairCharacher.name}/{_HairCharacher.name}.images/n/{MainTex[a].name}_n"));
                    materials[a].SetTexture("_Occlusion", Resources.Load<Texture>($"{_HairCharacher.name}/{_HairCharacher.name}.images/o/{MainTex[a].name}_o"));
                    materials[a].SetColor("_Color_Hair", ColorHair);
                    if (CustomColor == true)
                    {
                        materials[a].SetInt("_CUSTOM_COLOR", 1);
                    }
                    if (CustomColor == false)
                    {
                        materials[a].SetInt("_CUSTOM_COLOR", 0);
                    }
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