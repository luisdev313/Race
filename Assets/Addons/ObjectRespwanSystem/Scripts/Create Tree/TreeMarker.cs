using System.Collections;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Create_Tree
{
    // Auto-added to every spawned tree. Tells the respawner when this one is gone.
    public class TreeMarker : MonoBehaviour
    {
        [HideInInspector] public TreeRespawner owner;
        [HideInInspector] public Vector3 spawnPosition;

        void OnDestroy()
        {
            if (owner != null && Application.isPlaying)
                owner.ScheduleRespawn(spawnPosition);
        }
    }
}