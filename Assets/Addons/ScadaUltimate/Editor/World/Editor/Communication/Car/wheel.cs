using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Communication.Car
{
    public class wheel : EditorWindow
    {
        GUIStyle Title, Button;
        public GameObject _wheel;
        public Material[] materials;
        public Color32 Colorwheel;
        public bool CustomColor;
        public Texture[] MainTex;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/Communication/Car/wheel")]
        static void DoIt()
        {
            GetWindow<wheel>($"wheel Version {Version}");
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
            GUILayout.Label("wheel Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/World/Communication/Car/wheel");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
               "_wheel","materials","CustomColor","Colorwheel"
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
                    materials[a].SetTexture("_Normal_Map", Resources.Load<Texture>($"{_wheel.name}  /  {_wheel.name}.images/n/{MainTex[a].name}_n"));
                    materials[a].SetTexture("_specular", Resources.Load<Texture>($"{_wheel.name} / {_wheel.name}.images/s/{MainTex[a].name}_s"));
                    materials[a].SetTexture("_parallax", Resources.Load<Texture>($"{_wheel.name} / {_wheel.name}.images/p/{MainTex[a].name}_p"));
                    materials[a].SetTexture("_occlusion", Resources.Load<Texture>($"{_wheel.name}/{_wheel.name}.images/o/{MainTex[a].name}_o"));
                    materials[a].SetColor("_Color", Colorwheel);
                    if (CustomColor == true)
                    {
                        materials[a].SetInt("_USE_COLOR", 1);
                    }
                    if (CustomColor == false)
                    {
                        materials[a].SetInt("_USE_COLOR", 0);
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