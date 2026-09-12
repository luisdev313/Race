using Assets.ScadaUltimate.Scripts.Softbody;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Physics.Tools
{
    public class PhysicsWorld : EditorWindow
    {
        static float version = 1.5f;
        [Header("Soft Body For Genesis 8 Character")]
        public GameObject Characher;
        [Header("Soft Body For Rain")]
        public GameObject Rain;
        [Header("Grass Soft Body")]
        public GameObject Grass;
        [Header("Cut Tree ")]
        public GameObject Tree;

        public bool Genesis8Softbody,SoftBody;
        [SerializeField] LayerMask GrassLayer;
        [MenuItem("Engine/Scada Ultimate/World/Physics/Tools/Physics World")]
        static void DoIt()
        {
            GetWindow<PhysicsWorld>($"Physics World Version {version}");
        }
        private void OnGUI()
        {
            Content();
        }
        void Content()
        {
            var css = new GUIStyle()
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                normal =
                {
                    textColor = Color.white
                }
            };
            GUILayout.Label($"Physics World Physics Version {version}", css);
            string[] name = {
                "Genesis8Softbody",
                "SoftBody",
                "Rain",
                "Grass","GrassLayer","Tree",
                "Characher"
            };
            Options(name);
            var Characher = GUILayout.Button("Create SoftBody on Characher");
            var Rain = GUILayout.Button("Create SoftBody on Rain");
            var Grass = GUILayout.Button("Create Dynamic Grass");
            var Tree = GUILayout.Button("Create Cut Tree");
            if (Characher)
            {
                _Characher();
            }
            if (Rain)
            {
                                _Rain();
            }
            if (Grass)
            {
                _Grass();
            }
            if (Tree)
            {
                _Tree();
            }
        }
        void _Rain()
        {
            var script = Rain.AddComponent<SoftbodyPhysics>();
        }
        void _Characher()
        {
            var script=  Characher.AddComponent<Genesis8SoftbodyPhysics>();
            script.characterRoot = GameObject.Find("hip").transform;
            script.buttJiggleIntensity = 2;
            script.springStiffness = 22.4f;
        }
        void _Grass()
        {
            var script = Grass.AddComponent<DynamicGrass>();
            script.interactionLayers = GrassLayer;
        }
        void _Tree()
        {
          Tree.AddComponent<CutTreeMesh>();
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