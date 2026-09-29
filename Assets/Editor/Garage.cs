
using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class Garage : EditorWindow
    {
 
        public Mouse.MouseGarage MouseGarage = new Mouse.MouseGarage();
        [MenuItem("Engine/Garage")]
        static void DoIt()
        {
            GetWindow<Garage>("Garage");
        }
        private void OnGUI()
        {
             
       
         
       
        }
     
        void Options(string[] Options)
        {
            foreach(var Item in Options)
            {
                SerializedObject @object = new SerializedObject(this);
                SerializedProperty property = @object.FindProperty(Item);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
    }
}