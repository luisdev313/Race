 
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Shape
{
    public class Shape : EditorWindow
    {
        [Header("SkinnedMeshRenderer Shape")]
        public SkinnedMeshRenderer Source;
        public SkinnedMeshRenderer Target;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Shape")]
        static void DoIt()
        {
            GetWindow<Shape>();
        }
        private void OnGUI()
        {
            string[] name = new string[]
            {
                "Source","Target"
            };
            Options(name);
            var btn = GUILayout.Button("Create Mesh");
            if (btn)
            {
                setData();
            }
        }
        void setData()
        {
            var a = new GameObject();
            a.name = "Share Mesh";
            var Scripts = a.AddComponent<Assets.ScadaUltimate.Scripts.Shapes.Shape>();
            Scripts.Source = Source;
            Scripts.Target = Target;
        }
        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property  =@object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property, true);
                @object.ApplyModifiedProperties();
            }
        }
    }
}