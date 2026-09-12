using System.Collections;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Create_Object
{
    public class RespwanObjects : MonoBehaviour
    {
        public Mesh MeshObject;
        public Object _Object;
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
            Gizmos.DrawMesh(MeshObject, transform.position, transform.rotation, transform.localScale);
        }
        void Respwan()
        {
            var obj = Instantiate(_Object) as GameObject;
            obj.name = _Object.name;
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