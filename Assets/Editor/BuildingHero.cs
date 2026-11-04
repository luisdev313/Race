using Assets.Scripts.CarBluePrint;
using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class BuildingHero : EditorWindow
    {
        [Header("Mesh Player")]
        public Mesh[] AnimationsDriver;
        [Header("Player Data")]
        public Object _Player;
        public RuntimeAnimatorController controller;
        public string AnimationPlayer;
        [Header("Position Data")]
        public Vector3 Position;
        public Vector3 Rotation;
        public Vector3 Scale;
        [MenuItem("Engine/Building Hero")]
        static void DoIt()
        {
            GetWindow<BuildingHero>();
        }
        private void OnGUI()
        {
            _Player = AssetDatabase.LoadAssetAtPath<Object>("Assets/Library/Objects/Charachers/VANDAME/VANDAME.fbx");
            controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Library/Animations/Player.controller");
            string[] Name = new string[]
            {
                "AnimationsDriver",  "_Player",  "controller",  "AnimationPlayer",  "Position",  "Rotation",  "Scale",
            };
            Options(Name);
            var btn = GUILayout.Button("Create Hero");
            if (btn)
            {
                var hero = new GameObject();
                hero.name = "Hero";
                var Scripts = hero.AddComponent<Assets.Scripts.CarBluePrint.BluePrintHero>();
                Scripts.AnimationsDriver = AnimationsDriver;
                Scripts._Player = _Player;
                Scripts.controller = controller;
                Scripts.AnimationPlayer = AnimationPlayer;
                Scripts.Position = Position;
                Scripts.Rotation = Rotation;
                Scripts.Scale = Scale;
            }
        }
        void Options(string[] Name)
        {
            foreach (var Item in Name)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Item);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}