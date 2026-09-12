using Assets.Public_Transportation.Scripts.Boat.AI;
using Assets.Public_Transportation.Scripts.Cars.AI;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Boat.Mouse
{
    [CustomEditor(typeof(RoadBoat))]
    public class RoadMouseClick : UnityEditor.Editor
    {
        void OnSceneGUI()
        {
            Event e = Event.current;

            if (e.type == EventType.MouseMove || e.type == EventType.MouseDown)
            {
                // 2D mouse position in Scene View (screen space)
                Vector2 mousePos = e.mousePosition;

                // Convert to world position (3D)
                Ray ray = HandleUtility.GUIPointToWorldRay(mousePos);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (e.button == 0 && e.type == EventType.MouseDown) // Left mouse button
                    {
                        Vector3 worldPos = hit.point;
                        GameObject.FindObjectOfType<RoadBoat>().StartBoatRoad = worldPos;
                    }
                    if (e.button == 1 && e.type == EventType.MouseDown) // Right mouse button
                    {
                        Vector3 worldPos = hit.point;
                        GameObject.FindObjectOfType<RoadBoat>().transform.position = worldPos;
                    }
                }

                e.Use(); // consume the event
            }
        }
    }
}