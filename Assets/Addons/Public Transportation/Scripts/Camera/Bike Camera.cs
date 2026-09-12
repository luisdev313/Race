using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Camera
{
    public class Bike_Camera : MonoBehaviour
    {
        [Header("Camera Settings")]
        public CinemachineCamera cinemachineCamera;
        public CinemachineFollow CinemachineFollow;
        public GameObject Camera;
        [Header("Camera Options")]
        [Range(0f, 1f)]
        public float SpeedCamera = 0.5f;
        public Vector3 CameraPosition;
        private void Start()
        {
            GetCameraSettings();
        }
        private void Update()
        {
            GetPositionCamera();
        }
        void GetPositionCamera()
        {
            CinemachineFollow.FollowOffset = new Vector3(0, 1.65f, -2.68f);
            cinemachineCamera.Follow = Camera.transform;
            CameraPosition = Input.mousePosition *SpeedCamera;
            MoveCamera();
        }
        private void MoveCamera()
        {
            Camera.transform.rotation = Quaternion.Euler(CameraPosition.y, CameraPosition.x,0);
        }
        void GetCameraSettings()
        {
            cinemachineCamera = GameObject.FindObjectOfType<CinemachineCamera>();
            CinemachineFollow = GameObject.FindObjectOfType<CinemachineFollow>();
            CreateCamera();
        }
        void CreateCamera()
        {
            var cam = new GameObject();
            cam.name = "CameraBike";
            cam.transform.SetParent(transform);
            cam.transform.localPosition = Vector3.zero;
            Camera = cam;
        }
    }
}