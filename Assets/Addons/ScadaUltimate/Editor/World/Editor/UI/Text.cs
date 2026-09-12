using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.ScadaUltimate.Scripts.Text
{
    public class Text : EditorWindow
    {
        [Header("Text")]
        public Texture2D[] Alphabet;
        public Texture2D BackgroundImage;
        public RenderTexture BackgroundVideo;
        public string _Text;
        [Header("Shader Text")]
        public  Shader TextShader;
        [Header("Text Options")]
        public bool VerticalText;
        public bool HorizontalText;
        public float Spacing;
        public float Left,Right,Top,Bottom;
        [Header("Material Options")]
        public bool UseBackgroundImage;
        public bool UseBackgroundVideo;
        public bool UseGradient;
        public bool UseEmission;
        public bool UseEmissionGradient;
        public bool GRADIENTOPTIONS;
        [Header("Material Colors")]
        public Color32 Color= new Color32(255, 255, 255, 255);
        public Color32 Color1Gradient= new Color32(255, 255, 255, 255);
        public Color32 Color2Gradient= new Color32(255, 255, 255, 255);
        public Color32 ColorEmission = new Color32(255, 255, 255, 255);
        public Color32 UseEmissionColor1Gradient = new Color32(255, 255, 255, 255);
        public Color32 UseEmissionColor2Gradient = new Color32(255, 255, 255, 255);
        [Header("Material Value")]
        public float ValueEmission;
        [Header("Layout")]
        public TextAnchor PositionLayout = TextAnchor.UpperCenter;
        [MenuItem("Engine/Scada Ultimate/UI/Text/Text Builder")]
        static void ShowWindow()
        {
            GetWindow<Text>("Text Builder");
           
        }
         void GetShader()
        {
            TextShader = Shader.Find("ScadaUltimate/UI/Text");
        }
        void OnGUI()
        {
           
            var css = new GUIStyle();
            css.alignment = TextAnchor.MiddleCenter;
            css.fontSize = 20;
            css.fontStyle = FontStyle.Bold;
            css.normal.textColor = UnityEngine.Color.white;
            GUILayout.Label("Text Builder", css);
            Content();
            GetShader();
        }
        void _EventSystem()
        {
          if(GameObject.FindFirstObjectByType<EventSystem>()== null)
            {
                var EventSystem = new GameObject();
                EventSystem.name = "EventSystem";
                EventSystem.AddComponent<EventSystem>();
              
            }
        }
        void Content()
        {
            string[] Name = new string[]
            { 
                "_Text",
                "TextShader",
                "Alphabet",
                "BackgroundImage",
                "BackgroundVideo",
                "VerticalText",
                "HorizontalText",
                "Spacing",
                "Left",
                "Right",
                "Top",
                "Bottom",
                "UseBackgroundImage",
                "UseBackgroundVideo",
                "UseGradient",
                "UseEmission",
                "UseEmissionGradient",
                "Color",
                "Color1Gradient",
                "Color2Gradient",
                "ColorEmission",
                "UseEmissionColor1Gradient",
                "UseEmissionColor2Gradient",
                "ValueEmission","PositionLayout" 
            };
            Options(Name);
            var btnBuild = GUILayout.Button("Build Text");
            if (btnBuild)
            {
                _EventSystem();
                BuiderText();
            }
        }
        void BuiderText()
        {
            var TextObject = new GameObject();
            TextObject.name = "Text";

            var Canvas = new GameObject();
            Canvas.name = "Canvas";
            Canvas.transform.SetParent(TextObject.transform);
            Canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            Canvas.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            Canvas.AddComponent<GraphicRaycaster>();
            // Add RectTransform to Canvas if it doesn't exist
            if (Canvas.GetComponent<RectTransform>() == null)
            {
                Canvas.AddComponent<RectTransform>();
            }

            if (VerticalText == true)
            {
                var layout = Canvas.AddComponent<VerticalLayoutGroup>();
                layout.spacing = Spacing;
                layout.childAlignment = PositionLayout;
                layout.padding = new RectOffset((int)Left, (int)Right, (int)Top, (int)Bottom);
            }
            if (HorizontalText == true)
            {
                var layout = Canvas.AddComponent<HorizontalLayoutGroup>();
                layout.childAlignment =  PositionLayout ;
                layout.spacing = Spacing;
                layout.padding = new RectOffset((int)Left, (int)Right, (int)Top, (int)Bottom);
            }

            var Source = _Text.ToCharArray();
            int a;
            int b = Source.Length;

            for (a = 0; a < b; a++)
            {
                var imageObject = new GameObject();
                imageObject.name = $"Image{a}";
                imageObject.transform.SetParent(Canvas.transform);

                // Add RectTransform to image object
                if (imageObject.GetComponent<RectTransform>() == null)
                {
                 imageObject.AddComponent<RectTransform>();
                     
                
                }

                // Add Image component to the image object (NOT to Text object)
                var imageComponent = imageObject.AddComponent<Image>();

                // Create material with shader
                var material = new Material(TextShader);
                imageComponent.material = material;

                // Set material properties
                if (UseBackgroundImage == true)
                {
                    material.SetInt("_USE_BACKGROUND_IMAGE", 1);
                    material.SetTexture("_Background_Image", BackgroundImage);
                }

                if (UseBackgroundVideo == true)
                {
                    material.SetInt("_USE_BACKGROUND_VIDEO", 1);
                    material.SetTexture("_Background_Video", BackgroundVideo);
                }

                if (UseEmission == true)
                {
                    material.SetInt("_USE_EMISSION", 1);
                    material.SetColor("_Color_Emission", ColorEmission);
                    material.SetFloat("_Value_Emission", ValueEmission);
                }

                if (UseGradient == true)
                {
                    material.SetInt("_USE_GRADIENT", 1);
                    material.SetColor("_Color_1_Gradient", Color1Gradient);
                    material.SetColor("_Color_2_Gradient", Color2Gradient);
                }

                if (UseEmissionGradient == true)
                {
                    material.SetInt("_USE_EMISSION_GRADIENT", 1);
                    material.SetColor("_Use_Emission_Color_1_Gradient", UseEmissionColor1Gradient);
                    material.SetColor("_Use_Emission_Color_2_Gradient", UseEmissionColor2Gradient);
                }

                material.SetColor("_Color", Color);

                // Find matching alphabet texture
                int c;
                int d = Alphabet.Length;
                for (c = 0; c < d; c++)
                {
                    string name = Alphabet[c].name.Split('.')[0];
                    if (name == Source[a].ToString())
                    {
                        material.SetTexture("_Text", Alphabet[c]);
                        imageComponent.sprite = null; // Clear default sprite
                        break;
                    }
                }
            }
        }

        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property, true);
                @object.ApplyModifiedProperties();
            }
        }
    }
}