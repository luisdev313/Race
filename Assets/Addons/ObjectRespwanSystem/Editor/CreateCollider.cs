using UnityEditor;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Editor
{
    public class CreateCollider : EditorWindow
    {
        public GameObject ObjectGame;
        public bool Object;
        public bool Player;
        public bool Tree;
        public PhysicsMaterial _Player;
        public PhysicsMaterial _Object;
        public PhysicsMaterial _Tree;
        public GameObject[] Objects;
        [MenuItem("Engine/Object Respwan System/Collider/Create Collider")]
        static void DoIt()
        {
            GetWindow<CreateCollider>("Create Collider");
        }
        private void OnGUI()
        {
            _Player = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/ObjectRespwanSystem/Player.physicMaterial");
            _Object = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/ObjectRespwanSystem/Object.physicMaterial");
            _Tree = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/ObjectRespwanSystem/Tree.physicMaterial");
            string[] Name = new string[] { "ObjectGame", "Object", "Player","Tree", "Objects" };
             Options(Name);
            var btn = GUILayout.Button("Create Collider");
            if(btn)
            {
                ColliderCreate();
            }
        }
        void ColliderCreate()
        {
            int a,b = Objects.Length;
            for(a = 0; a < b; a++)
            {
                var Script = ObjectGame.AddComponent<Assets.ObjectRespwanSystem.Scripts.Colliders.Collider>();
                Script.Object = Object;
                Script.Player = Player;
                Script._Player = _Player;
                Script._Object = _Object;
                Script.Objects = Objects;
                Script._Tree = _Tree;
            }
        }
        void Options(string[] Name)
        {
            int a,b = Name.Length;
            for (a = 0; a < b; a++)
            {
                 SerializedObject serializedObject = new SerializedObject(this);
                 SerializedProperty  property = serializedObject.FindProperty(Name[a]);
                 EditorGUILayout.PropertyField(property);
                serializedObject.ApplyModifiedProperties();
            }
        }
    }
}