using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.UI
{
    public class Image : EditorWindow
    {
        public Material Material;
        public Texture2D Texture;
        public Color32 NormalColor, NormalColorEmission, GradientColor1, GradientColor2, GradientColor1Emission, GradientColor2Emission;
        public bool USEGRADIENTCOLOR, USEGRADIENTEMISSION, USENORMALCOLOR;
        public float ValueDeleteImage, ValueShowEmission;
        public   Shader shader;
        static float Version = 0.1f;
        [MenuItem("Engine/Scada Ultimate/UI/Image")]
        static void DoIt()
        {
            var Window = GetWindow<Image>();
            Window.title = $"Image Scada Ultimate Version:{Version}"; 
        }
         void ShaderCalling()
        {
            shader = Shader.Find("ScadaUltimate/UI/image");
        }
        private void OnGUI()
        {
            Content();
        }
        void Content()
        {
            ShaderCalling();
            string[] OptionsName = { "Material", "Texture", "USENORMALCOLOR", "NormalColor", "USEGRADIENTCOLOR", "GradientColor1", "GradientColor2", "USEGRADIENTEMISSION", "NormalColorEmission", "GradientColor1Emission", "GradientColor2Emission", "ValueShowEmission", "ValueDeleteImage" };
            Options(OptionsName);
            var btn = GUILayout.Button("Create Material");
            if (btn)
            {
                Submit();
            }
        }
        void Submit()
        {
            Material.shader = shader;
            Material.SetTexture("_Texture_Image", Texture);
            Material.SetColor("_NormalColor", NormalColor);
            Material.SetColor("_Normal_Color_Emission", NormalColorEmission);
            Material.SetColor("_Gradient_Color_1", GradientColor1);
            Material.SetColor("_Gradient_Color_2", GradientColor2);
            Material.SetColor("_Gradient_Color_1_Emission", GradientColor1Emission);
            Material.SetColor("_Gradient_Color_2_Emission", GradientColor2Emission);
            if(USEGRADIENTCOLOR == true)
            {
                Material.SetInt("_USE_GRADIENT_COLOR", 1);
            }
            if (USEGRADIENTCOLOR == false)
            {
                Material.SetInt("_USE_GRADIENT_COLOR", 0);
            }
            if (USEGRADIENTEMISSION == true)
            {
                Material.SetInt("_USE_GRADIENT_EMISSION", 1);
            }
            if (USEGRADIENTEMISSION == false)
            {
                Material.SetInt("_USE_GRADIENT_EMISSION", 0);
            }
            if (USENORMALCOLOR == true)
            {
                Material.SetInt("_USE_NORMAL_COLOR", 1);
            }
            if (USENORMALCOLOR == false)
            {
                Material.SetInt("_USE_NORMAL_COLOR", 0);
            }
            Material.SetFloat("_Value_Delete_Image", ValueDeleteImage);
            Material.SetFloat("_Value_Show_Emission", ValueShowEmission);
        }
        void Options(string[] Name)
        {
            int a,b = Name.Length;
            for(a=0;a<b;a++)
            {
                SerializedObject serialize = new SerializedObject(this);
                SerializedProperty serializedProperty = serialize.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(serializedProperty);
                serialize.ApplyModifiedProperties();
            }
        }
    }
}