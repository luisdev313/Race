using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.NATURE
{
    public class Grass : EditorWindow
    {
        GUIStyle Title, Button;
        public GameObject _Grass;
        public Color32 ColorGrass;
        public Material[] materials;
        [Range(0, 2555555)]
        public float FireShow;
        [Range(0, 1000000)]
        public float DeleteGrass;
        public Texture[] MainTex;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Nature/Grass")]
        static void DoIt()
        {
            GetWindow<Grass>($"Grass Version {Version}");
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
            GUILayout.Label("Grass Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/World/NATURE/Grass");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
               "_Grass","materials","ColorGrass","FireShow","DeleteGrass"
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
                    materials[a].SetTexture("_Normal_Map", Resources.Load<Texture>($"{_Grass.name}/{_Grass.name}.images/n/{MainTex[a].name}_n"));
                    materials[a].SetTexture("_Specular", Resources.Load<Texture>($"{_Grass.name}/{_Grass.name}.images/s/{MainTex[a].name}_s"));
                    materials[a].SetTexture("_Parallax", Resources.Load<Texture>($"{_Grass.name}/{_Grass.name}.images/p/{MainTex[a].name}_p"));
                    materials[a].SetTexture("_Occlusion", Resources.Load<Texture>($"{_Grass.name}/{_Grass.name}.images/o/{MainTex[a].name}_o"));
                    materials[a].SetColor("_Color", ColorGrass);
                    materials[a].SetFloat("_Fire_Show", FireShow);
                    materials[a].SetFloat("_Delete_Grass", DeleteGrass);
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