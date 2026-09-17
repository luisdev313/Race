using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.RoadTrafficSystem.Scripts.RoadSystem
{
    // Tracks every RoadCreator in the scene and handles endpoint-to-endpoint attaching.
    // Auto-created on demand — you don't need to add this manually.
    public class RoadNetwork : MonoBehaviour
    {
        public static RoadNetwork Instance { get; private set; }

        public List<RoadCreator> roads = new List<RoadCreator>();
        public float snapDistance = 3f;

        public static RoadNetwork GetOrCreate()
        {
            if (Instance != null) return Instance;

            Instance = FindFirstObjectByType<RoadNetwork>();
            if (Instance == null)
            {
                var go = new GameObject("RoadNetwork");
                Instance = go.AddComponent<RoadNetwork>();
            }
            Instance.Refresh();
            return Instance;
        }

        void OnEnable() => Instance = this;

        public void Refresh()
        {
            roads.Clear();
            roads.AddRange(FindObjectsByType<RoadCreator>(FindObjectsSortMode.None));
        }

        public void Register(RoadCreator road)
        {
            if (!roads.Contains(road)) roads.Add(road);
        }

        public void Unregister(RoadCreator road)
        {
            roads.Remove(road);
        }

        // Looks for a nearby start/end point on another road, for chaining roads together in Draw Mode.
        public bool TryFindSnapPoint(RoadCreator self, Vector3 worldPos, out Vector3 snapped, out RoadCreator otherRoad, out int otherIndex)
        {
            snapped = worldPos;
            otherRoad = null;
            otherIndex = -1;
            float best = snapDistance;

            foreach (var road in roads)
            {
                if (road == null || road == self || road.points.Count == 0) continue;

                int last = road.points.Count - 1;
                int[] endpoints = last == 0 ? new[] { 0 } : new[] { 0, last };

                foreach (int i in endpoints)
                {
                    Vector3 wp = road.transform.TransformPoint(road.points[i]);
                    float d = Vector3.Distance(wp, worldPos);
                    if (d < best)
                    {
                        best = d;
                        snapped = wp;
                        otherRoad = road;
                        otherIndex = i;
                    }
                }
            }
            return otherRoad != null;
        }

        // Welds roadA's point at indexA onto roadB's point at indexB and records the connection both ways.
        public void Attach(RoadCreator roadA, int indexA, RoadCreator roadB, int indexB)
        {
            Vector3 worldPoint = roadB.transform.TransformPoint(roadB.points[indexB]);
            roadA.points[indexA] = roadA.transform.InverseTransformPoint(worldPoint);

            var connA = new RoadConnection { connectedRoad = roadB, connectedPointIndex = indexB };
            var connB = new RoadConnection { connectedRoad = roadA, connectedPointIndex = indexA };

            if (indexA == 0) roadA.startConnection = connA; else roadA.endConnection = connA;
            if (indexB == 0) roadB.startConnection = connB; else roadB.endConnection = connB;

            roadA.RegenerateMesh();
        }
    }
}