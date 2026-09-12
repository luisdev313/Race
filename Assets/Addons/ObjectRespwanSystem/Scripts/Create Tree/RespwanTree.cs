using System.Collections;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Create_Tree
{
    public class RespwanTree : MonoBehaviour
    {
        public Mesh MeshTree;
        public Object _Tree;
        public bool IsRespwan;
        private void Start()
        {
            Respwan();
        }
        private void Update()
        {
            Validate();
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.darkBlue;
            Gizmos.DrawMesh(MeshTree, transform.position, transform.rotation, transform.localScale);
        }
        void Respwan()
        {
            var obj = Instantiate(_Tree) as GameObject;
            obj.name = _Tree.name;
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;
            obj.transform.localScale = transform.localScale;
            IsRespwan=true;
        }
        private void Validate()
        {
            if(IsRespwan == true)
            {
                Destroy(this.gameObject);
            }
        }
    }
}