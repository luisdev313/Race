using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.CarBluePrint
{
    public class BluePrintHero : MonoBehaviour
    {
        [Header("Mesh Player")]
        public Mesh[] AnimationsDriver;
        [Header("Player Data")]
        public Object _Player;
        public RuntimeAnimatorController controller;
        public string AnimationPlayer;
        public BluePrintCars cars;
        bool RespwanPlayer;
        [Header("Position Data")]
        public Vector3 Position;
        public Vector3 Rotation;
        public Vector3 Scale;
        private void Update()
        {
            cars = GameObject.FindObjectOfType<BluePrintCars>();
            Respwan();
        }
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;
            int a;
            int b = AnimationsDriver.Length;
            for (a = 0; a < b; a++)
            {
                Gizmos.DrawMesh(AnimationsDriver[a], transform.position, transform.rotation, transform.localScale);
            }
        }
        void Respwan()
        {
            if(RespwanPlayer == false)
            {
                var obj = Instantiate(_Player) as GameObject;
                obj.name = _Player.name;
                var Scripts = obj.GetComponent<Animator>();
                Scripts.applyRootMotion = false;
                Scripts.runtimeAnimatorController = controller;
                Scripts.Play(AnimationPlayer);
                obj.transform.SetParent(cars.spawnedCar.transform);
                obj.transform.localPosition = Position;
                obj.transform.localRotation = Quaternion.Euler(Rotation);
                obj.transform.localScale = Scale;
                cars.DeleteScripts();
                RespwanPlayer = true;
                DeleteScripts();
            }

        }
        public void DeleteScripts()
        {
            Destroy(this.gameObject);
        }
    }
}