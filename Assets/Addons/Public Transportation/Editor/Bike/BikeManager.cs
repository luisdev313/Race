using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Bike
{
    public class BikeManager : EditorWindow
    {
        [MenuItem("Engine/Public Transportation/Bike/Bike Manager")]
        static void DoIt()
        {
            GetWindow<BikeManager>();
        }
        private void OnGUI()
        {
            var Table = new Class_For_All.AddOptions();
            Table._Button();
            var btn = GUILayout.Button("Bike Collider",Table.Button);
            var btn1 = GUILayout.Button("Bike Move", Table.Button);
            var btn2 = GUILayout.Button("Bike Audio", Table.Button);
            if (btn)
            {
                ShowEditor(new BikeCollider());
            }
            if (btn1)
            {
                ShowEditor(new BikeMove());
            }
            if (btn2)
            {
                ShowEditor(new AudioBike());
            }
        }
        void ShowEditor(EditorWindow editor)
        {
            editor.Show();
        }
    }
}