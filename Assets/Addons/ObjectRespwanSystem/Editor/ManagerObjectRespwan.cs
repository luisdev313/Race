using Assets.ObjectRespwanSystem.Scripts.Manager;
using UnityEditor;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Editor
{
    public class ManagerObjectRespwan : EditorWindow
    {
        public ManagerRespwanSystem Manager;
        public Object[] Objects;
        [MenuItem("Engine/Object Respwan System/Object/Manager Object Respwan")]
        static void DoIt()
        {
            GetWindow<ManagerObjectRespwan>("Manager Object Respwan");
        }
        private void OnGUI()
        {
            string[] Name = new string[]
            {
                "Manager","Objects"
            };
            Options(Name);
            var btn = GUILayout.Button("Manager Object Respwan");
            var btn2 = GUILayout.Button("Backup Object Respwan System");
            if (btn)
            {
                ManagerObject();
            }
            if (btn2)
             {
                 Backup();
            }
        }
        void ManagerObject()
        {
            var a = new GameObject();
            a.name = $"Manager Object Respwan System";
            a.AddComponent<ManagerRespwanSystem>().Objects=Objects;
        }
        void Backup()
        {
            Manager.Objects = Objects;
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