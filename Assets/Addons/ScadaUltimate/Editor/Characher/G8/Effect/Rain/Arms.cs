using UnityEngine;
using UnityEditor;

namespace Assets.ScadaUltimate.Editor.Characher.G8.Effect.Rain
{
    public class Arms : EditorWindow
    {
        public SkinnedMeshRenderer Player;
        public float ValueDeleteRain;
        public bool UseColor;
        public Color32 Color;
        public string NameMat = "Arms";

        private Shader _shader;
        private string[] _tags;
        private readonly string[] _fieldNames = { "Player", "ValueDeleteRain", "UseColor", "Color" };

        [MenuItem("Engine/Scada Ultimate/Characher/G8/Effect/Rain/Arms")]
        static void DoIt() => GetWindow<Arms>();

        private void OnEnable()
        {
            _shader = Shader.Find("ScadaUltimate/G8/Effect/Arms");
            _tags = new string[] { "_Color", "_USE_COLOR", "_Value_Delete_Rain" };
        }

        private void OnGUI()
        {
            DrawFields();

            if (_shader == null)
            {
                EditorGUILayout.HelpBox("Shader 'ScadaUltimate/G8/Effect/Arms' not found!", MessageType.Error);
                return;
            }

            if (GUILayout.Button($"Create Rain On {NameMat}"))
                Submit();
        }

        void Submit()
        {
            if (Player == null)
            {
                UnityEngine.Debug.LogError("Player SkinnedMeshRenderer is not assigned.");
                return;
            }

            // ✅ Get a copy, modify it, assign it back
            var mats = Player.sharedMaterials;
            bool found = false;

            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null) continue;

                // ✅ Strip " (Instance)" suffix from name before comparing
                string cleanName = mats[i].name.Replace(" (Instance)", "");
                if (cleanName != NameMat) continue;

                var mat = new Material(_shader)
                {
                    name = $"{NameMat}@Rain_Mat"
                };

                mat.SetFloat(_tags[2], ValueDeleteRain);       // _Value_Delete_Rain
                mat.SetFloat(_tags[1], UseColor ? 1f : 0f);    // _USE_COLOR (Float, not Int)
                mat.SetColor(_tags[0], Color);                  // _Color

                mats[i] = mat;
                found = true;
            }

            if (!found)
            {
                UnityEngine.Debug.LogWarning($"No material named '{NameMat}' found on {Player.name}.");
                return;
            }

            // ✅ Assign the modified array back to the renderer
            Player.sharedMaterials = mats;
            UnityEngine.Debug.Log($"Rain material applied to '{NameMat}' successfully.");
        }

        void DrawFields()
        {
            // ✅ One SerializedObject for all fields, not one per field per frame
            var so = new SerializedObject(this);
            so.Update();
            foreach (var name in _fieldNames)
            {
                var prop = so.FindProperty(name);
                if (prop != null)
                    EditorGUILayout.PropertyField(prop, true);
            }
            so.ApplyModifiedProperties();
            Player.name = "Rain_Effect";
        }
    }
}