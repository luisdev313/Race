using System.Collections;
using UnityEngine;

namespace Assets.ScadaUltimate.Scripts.Shapes
{
    public class Shape : MonoBehaviour
    {
        [Header("SkinnedMeshRenderer Shape")]
        public SkinnedMeshRenderer Source;
        public SkinnedMeshRenderer Target;
        [Header("Mesh Shape")]
        public Mesh SourceMesh;
        private void Start()
        {
            GetMesh();
        }
        void GetMesh()
        {
            SourceMesh = Source.sharedMesh;
            SetMesh();
        }
        void SetMesh()
        {
            Target.sharedMesh = SourceMesh;
        }
    }
}