using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Camera
{
    public class BoatCamera : MonoBehaviour
    {
        Transform Boat;
        CinemachineCamera Follow;
        Vector3 PositionCamera;
        [Range(0,1)]
        public float MoveSpeedCamera = 0.5f;
        GameObject Cam;
        private void Start()
        {
            GetBoat();
            CreateCam();
        }
        void GetBoat()
        {
            Follow = GameObject.FindObjectOfType<CinemachineCamera>();
            Boat = this.transform;
        }
        private void Update()
        {
            GetPosition();
            MoveCam();
        }
        void GetPosition()
        {
        
            PositionCamera = new Vector3(Input.mousePosition.y, Input.mousePosition.x, 0);
        }
        void CreateCam()
        {
            Cam = new GameObject("BoatCamera");
            Cam.transform.SetParent(Boat);
            Cam.transform.localPosition = Vector3.zero ;
            Follow.Follow = Cam.transform;
        }
        void MoveCam()
        {
            Cam.transform.rotation= Quaternion.Euler(PositionCamera.x * MoveSpeedCamera, PositionCamera.y * MoveSpeedCamera, 0);
        }
    }
}