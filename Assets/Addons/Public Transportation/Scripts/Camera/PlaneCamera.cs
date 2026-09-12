using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Camera
{
    public class PlaneCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        public CinemachineCamera camera;
        public CinemachineFollow follow;
        public Transform _Cam;
        [Range(0f, 1f)]
        public float Speed;
        private void Start()
        {
            GetData();
        }
        void GetData()
        {
            camera = GameObject.FindObjectOfType<CinemachineCamera>();
            follow = camera.GetComponent<CinemachineFollow>();
            SetData();
        }
        void SetData()
        {
            var CameraObject = new GameObject();
            CameraObject.name = "Cam AirPort";
            CameraObject.transform.SetParent(transform) ;
            camera.Follow = CameraObject.transform;
            follow.FollowOffset = new Vector3(0, 5.21f, -25.6f);
            CameraObject.transform.localPosition = Vector3.zero;
            CameraObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
            _Cam = CameraObject.transform;
        }
        private void Update()
        {
            _Cam.transform.rotation = Quaternion.Euler(Input.mousePosition.y * Speed, Input.mousePosition.x * Speed, 0);
        }
    }
}