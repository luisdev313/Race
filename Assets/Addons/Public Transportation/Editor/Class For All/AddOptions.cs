using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
namespace Assets.Public_Transportation.Editor.Class_For_All
{
    internal class AddOptions:EditorWindow
    {
        public GUIStyle Title;
        public GUIStyle Content;
        public GUIStyle Button;
        public void AddOption(string[] Name,EditorWindow window)
        {
            int a;
            int b = Name.Length;
            for (a = 0; a < b; a++)
            {
                SerializedObject @object = new SerializedObject(window);
                SerializedProperty property = @object.FindProperty(Name[a]);
                EditorGUILayout.PropertyField(property);
                @object.ApplyModifiedProperties();
            }
        }
        public void _Title()
        {
            Title = new GUIStyle();
            Title.alignment = TextAnchor.MiddleCenter;
            Title.fontSize = 30;
            Title.normal.textColor = Color.white;
        }
        public void _Content()
        {
            Content = new GUIStyle();
            Content.alignment = TextAnchor.UpperLeft;
            Content.fontSize = 20;
            Content.normal.textColor = Color.blueViolet;
        }
        public void _Button()
        {
            Button = new GUIStyle();
            Button.alignment = TextAnchor.MiddleCenter;
            Button.fontSize = 18;
            Button.normal.textColor = Color.darkGoldenRod;
            Button.fontStyle = FontStyle.Bold;
            Button.margin = new RectOffset(0, 0, 50, 0);
        }
    }
    
}
