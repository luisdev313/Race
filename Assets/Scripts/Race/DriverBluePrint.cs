using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Race
{
    public class DriverBluePrint : MonoBehaviour
    {

        public Mesh[] meshes;
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.darkRed;
            foreach(var MeshCar in meshes)
            {
                Gizmos.DrawMesh(MeshCar, transform.position,transform.rotation);
            }
        }
    }
}