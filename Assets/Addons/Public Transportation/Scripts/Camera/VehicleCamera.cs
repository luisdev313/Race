using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace Assets.Public_Transportation.Scripts.Camera
{
    public class VehicleCamera : MonoBehaviour
    {
        [Header("Camera Settings")]
        public CinemachineCamera Follow;
        public GameObject TargetCamera;
        public Vector3 RotationCamera;
        [Range(0.1f, 10f)]
        public float MoveSpeedCamera = 1f;
        public Vector3 OffsetCamera;
        [Header ("Vehicle Settings")]
        public GameObject Vehicle;
        private void Start()
        {
            GetData();
        }
        public void GetData()
        {
            Follow = GameObject.FindObjectOfType<CinemachineCamera>();
            OffsetCamera = new Vector3(0f, 1F, -12.89F);
            var CameraObject= new GameObject("CameraTarget");
            CameraObject.transform.SetParent(Vehicle.transform);
            CameraObject.transform.localPosition = Vector3.zero;
            CameraObject.name = "CameraTarget";
            TargetCamera = CameraObject;
            Follow.Follow = CameraObject.transform;
            try
            {
                Follow.GetComponent<CinemachineFollow>().FollowOffset = OffsetCamera;
            }
            catch
            {
                Debug.LogWarning("CinemachineFollow component not found on the Follow camera.");
            }
            
        }
        private void Update()
        {
        
            SetRotationCamera();
        }
        public void SetRotationCamera()
        {
            RotationCamera = Input.mousePosition ;
            MoveCamera();
        }
        public void MoveCamera()
        {
            TargetCamera.transform.rotation = Quaternion.Euler(RotationCamera.y * MoveSpeedCamera , RotationCamera.x * MoveSpeedCamera, 0);
        }
    }
}