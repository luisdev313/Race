using Assets.Public_Transportation.Editor.Boat.AI;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat
{
    public class ManagerBoat : EditorWindow
    {
        [MenuItem("Engine/Public Transportation/Boat/Manager Boat")]
        static void DoIt()
        {
           GetWindow<ManagerBoat>("Manager Boat");
        }
        private void OnGUI()
        {
            var classForAll = new Class_For_All.AddOptions();
            classForAll._Button();
            classForAll._Title();
             GUILayout.Label("Manager Boat", classForAll.Title);
             GUILayout.Space(10);
             if (GUILayout.Button("Boat Collider", classForAll.Button))
             {
                Content(new Boat_Collider());
             }
            if (GUILayout.Button("Boat Move", classForAll.Button))
            {
                Content(new BoatMove());
            }
            if (GUILayout.Button("Boat Audio", classForAll.Button))
            {
                Content(new AudioBoat());
            }
            if (GUILayout.Button("Camera Boat", classForAll.Button))
            {
                Content(new CameraBoat());
            }
            if (GUILayout.Button("Boat AI", classForAll.Button))
            {
                Content(new AI.BoatAI());
            }
            if (GUILayout.Button("Boat Road", classForAll.Button))
            {
                Content(new AI.BoatRoad());
            }
        }
        void Content(EditorWindow window)
        {
            window.Show();
        }
    }
}