using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.ScadaUltimate.Editor.Characher.G8.Effect.Meakup
{
    public class Meakup : EditorWindow
    {
        public SkinnedMeshRenderer Player;
        public string[] TagsShader = new string[]
            {
                "Main_Texture","Normal_Map","Metallic","Ambient_Occlusion","_Color","_Color_Emission","_Value_Delete_Meakup","_Value_Show_Emission","_USE_COLOR"
            };
        public Shader Shader;
        public Color32 Color;
        public Color32 ColorEmission;
        public float ValueDeleteMeakup, ValueShowEmission;
        public string NameMatApplyMeakup;
        [Range(0,1)]
        public int UseColor;
        string[] Name = new string[]
        {
            "Player","Color","ColorEmission","ValueDeleteMeakup","Texture","ValueShowEmission","UseColor","NameMatApplyMeakup"
        };
        public Texture[] Texture;
        [MenuItem("Engine/Scada Ultimate/Characher/G8/Effect/Meakup/Meakup")]
        static void Window()
        {
            GetWindow<Meakup>();
        }
        private void OnGUI()
        {
            Content();
        }
        void Content()
        {
            Shader = UnityEngine.Shader.Find("ScadaUltimate/G8/Effect/Meakup");
            Options(Name);
            var btn = GUILayout.Button("Create Meakup");
            if (btn)
            {
                _Meakup();
            }
        }
        void _Meakup()
        {
            int b = Player.sharedMaterials.Length;

            // Guard against misconfigured arrays
            if (TagsShader.Length < 9 || Texture.Length < 4)
            {
                UnityEngine.Debug.LogError("TagsShader or Texture array is too small!");
                return;
            }

            // Copy the array first
            Material[] mats = Player.sharedMaterials;

            for (int a = 0; a < b; a++)
            {
                if (mats[a] != null && mats[a].name == NameMatApplyMeakup)
                {
                    var mat = new Material(Shader);
                    mat.name = $"{NameMatApplyMeakup}_Meakup";
                    mat.SetTexture(TagsShader[0], Texture[0]);
                    mat.SetTexture(TagsShader[1], Texture[1]);
                    mat.SetTexture(TagsShader[2], Texture[2]);
                    mat.SetTexture(TagsShader[3], Texture[3]);
                    mat.SetColor(TagsShader[4], Color);
                    mat.SetColor(TagsShader[5], ColorEmission);
                    mat.SetFloat(TagsShader[6], ValueDeleteMeakup);
                    mat.SetFloat(TagsShader[7], ValueShowEmission);
                    mat.SetFloat(TagsShader[8], UseColor);
                    mats[a] = mat;
                }
            }

            // Reassign the whole array back — this is required in Unity
            Player.sharedMaterials = mats;
            Player.name = $"Meakup_{NameMatApplyMeakup}";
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