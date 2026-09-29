#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Assets.Editor.Mouse
{
    [InitializeOnLoad]
    public class MouseGarage
    {
        public   Vector3 Position;

        public  MouseGarage() => SceneView.duringSceneGui += OnScene;

        void OnScene(SceneView view)
        {
            Event e = Event.current;
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

            Vector3 point;
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
                point = hit.point;
            else if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float d))
                point = ray.GetPoint(d);
            else
                return;

            Handles.SphereHandleCap(0, point, Quaternion.identity, 0.3f, EventType.Repaint);

            if (e.type == EventType.MouseMove)
                view.Repaint();

            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Library/Respwan/UI/Garage.prefab");
                if (prefab == null) return;

                Position = point;
                var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Undo.RegisterCreatedObjectUndo(obj, "Place Garage");
                obj.transform.SetPositionAndRotation(point, Quaternion.Euler(90, 0, 0));
                obj.transform.localScale = Vector3.one * 0.3f;

                e.Use();
            }
        }
    }
}
#endif