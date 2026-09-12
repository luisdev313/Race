using Assets.RoadTrafficSystem.Scripts.RoadSystem;
using System.Collections;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace Assets.RoadTrafficSystem.Editor
{
    [CustomEditor(typeof(RoadCreator))]
    public class RoadCreatorEditor : UnityEditor.Editor
    {
        RoadCreator _road;
        bool _drawMode;
        RoadCreator _hoverSnapRoad;
        int _hoverSnapIndex = -1;

        void OnEnable() => _road = (RoadCreator)target;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();

            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = _drawMode ? new Color(1f, 0.4f, 0.4f) : new Color(0.4f, 1f, 0.4f);
            if (GUILayout.Button(_drawMode ? "Stop Draw Mode  (Esc)" : "Start Draw Mode", GUILayout.Height(32)))
            {
                _drawMode = !_drawMode;
                SceneView.RepaintAll();
            }
            GUI.backgroundColor = prev;

            if (_drawMode)
            {
                EditorGUILayout.HelpBox(
                    "Click: add point (auto-attaches if close to another road's end)\n" +
                    "Backspace: remove last point   Enter / Esc: stop\n" +
                    "Drag existing points to reshape the curve",
                    MessageType.Info);
            }

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Regenerate Mesh")) _road.RegenerateMesh();
                if (GUILayout.Button("Clear Points"))
                {
                    Undo.RecordObject(_road, "Clear Road Points");
                    _road.points.Clear();
                    _road.RegenerateMesh();
                }
            }
        }

        void OnSceneGUI()
        {
            if (!_drawMode) return;

            Event e = Event.current;
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            bool hit = Physics.Raycast(ray, out RaycastHit info, 5000f);
            Vector3 targetPoint = hit ? info.point : ray.origin + ray.direction * 50f;

            _hoverSnapRoad = null;
            _hoverSnapIndex = -1;
            var net = RoadNetwork.GetOrCreate();
            if (net.TryFindSnapPoint(_road, targetPoint, out Vector3 snapped, out RoadCreator otherRoad, out int otherIdx))
            {
                targetPoint = snapped;
                _hoverSnapRoad = otherRoad;
                _hoverSnapIndex = otherIdx;
            }

            Handles.color = _hoverSnapRoad != null ? Color.cyan : Color.yellow;
            Handles.SphereHandleCap(0, targetPoint, Quaternion.identity, 0.5f, EventType.Repaint);

            if (_road.points.Count > 0)
            {
                Vector3 last = _road.transform.TransformPoint(_road.points[_road.points.Count - 1]);
                Handles.color = Color.white;
                Handles.DrawDottedLine(last, targetPoint, 4f);
            }

            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt)
            {
                Undo.RecordObject(_road, "Add Road Point");
                _road.points.Add(_road.transform.InverseTransformPoint(targetPoint));

                if (_hoverSnapRoad != null)
                {
                    Undo.RecordObject(_hoverSnapRoad, "Attach Road");
                    net.Attach(_road, _road.points.Count - 1, _hoverSnapRoad, _hoverSnapIndex);
                }

                _road.RegenerateMesh();
                e.Use();
            }
            else if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.Escape))
            {
                _drawMode = false;
                e.Use();
                Repaint();
            }
            else if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Backspace && _road.points.Count > 0)
            {
                Undo.RecordObject(_road, "Remove Road Point");
                _road.points.RemoveAt(_road.points.Count - 1);
                _road.RegenerateMesh();
                e.Use();
            }

            for (int i = 0; i < _road.points.Count; i++)
            {
                Vector3 wp = _road.transform.TransformPoint(_road.points[i]);
                EditorGUI.BeginChangeCheck();
                Vector3 moved = Handles.FreeMoveHandle(wp, 0.35f, Vector3.zero, Handles.SphereHandleCap);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(_road, "Move Road Point");
                    _road.points[i] = _road.transform.InverseTransformPoint(moved);
                    _road.RegenerateMesh();
                }
            }
        }
    }

    [CustomEditor(typeof(AttachRoad))]
    public class AttachRoadEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            var attach = (AttachRoad)target;

            GUI.enabled = attach.targetRoad != null;
            if (GUILayout.Button("Snap To Target Road", GUILayout.Height(28)))
            {
                Undo.RecordObjects(new Object[] { attach, attach.transform }, "Snap Attach Road");
                attach.SnapAndResize();
            }
            GUI.enabled = true;
        }
    }

    public static class RoadMenu
    {
        [MenuItem("GameObject/3D Object/Road Creator", false, 10)]
        static void CreateRoadCreator(MenuCommand cmd)
        {
            var go = new GameObject("RoadCreator");
            go.AddComponent<RoadCreator>();
            GameObjectUtility.SetParentAndAlign(go, cmd.context as GameObject);
            Undo.RegisterCreatedObjectUndo(go, "Create Road Creator");
            Selection.activeObject = go;
        }

        [MenuItem("GameObject/3D Object/Attach Road", false, 11)]
        static void CreateAttachRoad(MenuCommand cmd)
        {
            var go = new GameObject("AttachRoad");
            go.AddComponent<AttachRoad>();
            GameObjectUtility.SetParentAndAlign(go, cmd.context as GameObject);
            Undo.RegisterCreatedObjectUndo(go, "Create Attach Road");
            Selection.activeObject = go;
        }
    }
}