using System.Collections;
using Unity.Cinemachine;
using UnityEditor;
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
        [Header("Camera HUD Settings")]
        public Object CameraHudPrefab;
        private void Start()
        {
            GetData();
        }
        public void GetData()
        {
            Follow = GameObject.FindObjectOfType<CinemachineCamera>();
            OffsetCamera = new Vector3(0f, 1F, -2.7f);
         
            Follow.Follow = TargetCamera.transform;

            CreateCameraHud();
        }
        void CreateCameraHud()
        {
            var cameraHud =  Instantiate(CameraHudPrefab) as GameObject;
            cameraHud.name = "CameraHud";
            cameraHud.transform.SetParent(this.gameObject.transform);
            cameraHud.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            cameraHud.transform.rotation = Quaternion.Euler(90, 0, 0);
 

        }
        private void Update()
        {
            try
            {
                Follow.GetComponent<CinemachineThirdPersonFollow>().ShoulderOffset = OffsetCamera;
            }
            catch
            {
                Debug.LogWarning("CinemachineFollow component not found on the Follow camera.");
            }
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