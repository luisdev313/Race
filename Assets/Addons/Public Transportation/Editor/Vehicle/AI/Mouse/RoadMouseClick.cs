using Assets.Public_Transportation.Scripts.Cars.AI;
using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.AI.Mouse
{
    [CustomEditor(typeof(Road_Car))]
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
                        GameObject.FindObjectOfType<Road_Car>().StartRoad = worldPos;
                    }
                    if (e.button == 1 && e.type == EventType.MouseDown) // Right mouse button
                    {
                        Vector3 worldPos = hit.point;
                        GameObject.FindObjectOfType<Road_Car>().transform.position = worldPos;
                    }
                }

                e.Use(); // consume the event
            }
        }
    }
}