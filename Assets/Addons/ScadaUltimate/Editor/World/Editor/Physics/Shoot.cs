using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.Physics
{
    public class Shoot : EditorWindow
    {
        public GameObject weapon;
        public UnityEngine.Object _Shoot;
        public Vector3 Position;
        public Vector3 Rotation;
        [MenuItem("Engine/Scada Ultimate/World/Effect/Shoot")]
        static void DoIt()
        {
            GetWindow<Shoot>();
        }
        private void OnGUI()
        {
            _Shoot = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/ScadaUltimate/Fire.prefab");
            string[] Name = new string[] 
            {
                "weapon","_Shoot","Position","Rotation"
            };
            options(Name);
            var btn = GUILayout.Button("Shoot Weapon");
            if (btn)
            {
                var obj = Instantiate(_Shoot) as GameObject;
                obj.name = _Shoot.name;
                obj.transform.position = Position;
                obj.transform.rotation = Quaternion.Euler(Rotation);
                weapon.transform.SetParent(obj.transform);
            }
        }
        void options(string[] strings)
        {
            int a;
            int b = strings.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(strings[a]);
                EditorGUILayout.PropertyField(property, true);
                @object.ApplyModifiedProperties();
            }
        }
    }
}