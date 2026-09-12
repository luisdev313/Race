using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Physics
{
    public class Water : EditorWindow
    {
        GUIStyle Title, Button;
        public GameObject _Water;
        public Material[] materials;
        public Color32 ColorWater, Color1Grident, Color2Grident, Color1Grident1, Color2Grident1;
        public bool UseMoveWater, UseGrident, UseHover;
        [Range (0.0002f, 0.0006f)]
        public float SpeedMoveWater;
        [Range(0, 36.6f)]
        public float DeleteWater;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Water")]
        static void DoIt()
        {
            GetWindow<Water>($"Water Version {Version}");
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
            GUILayout.Label("Water Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/World/Physics/Water/Water");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
                 "materials","SpeedMoveWater","DeleteWater","ColorWater","Color1Grident","Color2Grident","Color1Grident1","Color2Grident1"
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
                    materials[a].SetColor("_Color", ColorWater);
                    materials[a].SetColor("_Color_1", Color1Grident);
                    materials[a].SetColor("_Color_2", Color2Grident);
                    materials[a].SetColor("_Color_1_2", Color1Grident1);
                    materials[a].SetColor("_Color_2_2", Color2Grident1);
                    materials[a].SetFloat("_Speed_Move", SpeedMoveWater);
                    materials[a].SetFloat("_Delete_Water", DeleteWater);
                    if (UseMoveWater == true)
                    {
                        materials[a].SetInt("_USE_MOVE_WATER", 1);
                    }
                    if (UseMoveWater == false)
                    {
                        materials[a].SetInt("_USE_MOVE_WATER", 0);
                    }
                    if (UseGrident == true)
                    {
                        materials[a].SetInt("_USE_GRIDENT", 1);
                    }
                    if (UseGrident == false)
                    {
                        materials[a].SetInt("_USE_GRIDENT", 0);
                    }
                    if (UseHover == true)
                    {
                        materials[a].SetInt("_USE_HOVER", 1);
                    }
                    if (UseHover == false)
                    {
                        materials[a].SetInt("_USE_HOVER", 0);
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