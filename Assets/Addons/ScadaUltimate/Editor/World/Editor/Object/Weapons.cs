using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Object
{
    public class Weapons : EditorWindow
    {
        GUIStyle Title, Button;
        public GameObject _Weapon;
        public Material[] materials;
        public Color32 ColorWeapon,ColorShow1, ColorShow2;
        public bool CustomColor, ShowWeapon, USEHOVER;
        public Texture[] MainTex;
        public Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/World/Weapons/Weapon")]
        static void DoIt()
        {
            GetWindow<Weapons>($"Weapon Version {Version}");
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
            GUILayout.Label("Weapon Scada Ultimate", Title);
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
            shader = Shader.Find("ScadaUltimate/World/Weapons/Weapons");
        }
        void ShowItem()
        {
            string[] Name = new string[]
            {
               "_Weapon","materials","CustomColor","ColorWeapon","ColorShow1","ColorShow2","ShowWeapon","USEHOVER"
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
                    materials[a].SetTexture("_NormalMap", Resources.Load<Texture>($"{_Weapon.name}/{_Weapon.name}.images/n/{MainTex[a].name}_n"));
                    materials[a].SetTexture("_SpecularMap", Resources.Load<Texture>($"{_Weapon.name}/{_Weapon.name}.images/s/{MainTex[a].name}_s"));
                    materials[a].SetTexture("_ParallaxMap", Resources.Load<Texture>($"{_Weapon.name}/{_Weapon.name}.images/p/{MainTex[a].name}_p"));
                    materials[a].SetTexture("_OcclusionMap", Resources.Load<Texture>($"{_Weapon.name}/{_Weapon.name}.images/o/{MainTex[a].name}_o"));
                    materials[a].SetColor("_Color_Weapons", ColorWeapon);
                    materials[a].SetColor("_Color_Show_2", ColorShow1);
                    materials[a].SetColor("_Color_Show_1", ColorShow2);
                    if (CustomColor == true)
                    {
                        materials[a].SetInt("_USE_COLOR", 1);
                    }
                    if (CustomColor == false)
                    {
                        materials[a].SetInt("_USE_COLOR", 0);
                    }
                    if (ShowWeapon == true)
                    {
                        materials[a].SetInt("_Show_Weapon", 1);
                    }
                    if (ShowWeapon == false)
                    {
                        materials[a].SetInt("_Show_Weapon", 0);
                    }
                    if (USEHOVER == true)
                    {
                        materials[a].SetInt("_USE_HOVER", 1);
                    }
                    if (USEHOVER == false)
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