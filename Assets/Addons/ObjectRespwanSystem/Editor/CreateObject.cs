using UnityEditor;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Editor
{
    public class CreateObject : EditorWindow
    {
        public Mesh MeshObject;
        public Object _Object;
        [MenuItem("Engine/Object Respwan System/Object/Create Object")]
        static void DoIt()
        {
            GetWindow<CreateObject>("Create Object");
        }
        private void OnGUI()
        {
            string[] Name=new string[]
            {
                "MeshObject",
                "_Object"
            };
            Options(Name);
            var btn = GUILayout.Button("Create Object");
            if(btn)
            {
                Content();
            }
        }
        void Content()
        {
            var Object = new GameObject();
            Object.name = $"Object@{_Object.name}";
            var Script = Object.AddComponent<ObjectRespwanSystem.Scripts.Create_Object.RespwanObjects>();
            Script.MeshObject = MeshObject;
            Script._Object = _Object;
        }
        void Options(string[] Name)
        {
            int a;
            int b = Name.Length;
            for(a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}