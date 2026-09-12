using UnityEditor;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Editor
{
    public class CreateTree : EditorWindow
    {
        public Mesh MeshTree;
        public Object _Tree;
        [MenuItem("Engine/Object Respwan System/Tree/Create Tree")]
        static void DoIt()
        {
            GetWindow<CreateTree>("Create Tree");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "MeshTree",
                "_Tree"
            };
            Options(Name);
            var btn = GUILayout.Button("Create Tree");
            if (btn)
            {
                Content();
            }
        }
        void Content()
        {
            var Object = new GameObject();
            Object.name = $"Tree@{_Tree.name}";
            var Script = Object.AddComponent<ObjectRespwanSystem.Scripts.Create_Tree.RespwanTree>();
            Script.MeshTree = MeshTree;
            Script._Tree = _Tree;
        }
        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}