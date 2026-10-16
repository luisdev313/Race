using Assets.ScadaUltimate.Scripts.World;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Scene
{
    public class TitleScreen : MonoBehaviour
    {
        [Header("Home Text")]
        public TMPro.TextMeshProUGUI Title;
        public TMPro.TextMeshProUGUI Version;
        public TMPro.TextMeshProUGUI CopyRight;
        public Time___Date WorldSystem;
        public Animator MoveCam;
        public Material[] ChangeColorCar;
        private void Start()
        {
            var red = Random.Range(0, 255);
            var green = Random.Range(0, 255);
            var blue = Random.Range(0, 255);
            var Colors = new Color32((byte)red, (byte)green, (byte)blue, 255);
            Title.color = Colors;
            Version.text = $"Build {Application.version}";
            CopyRight.text = $"Copyright © {System.DateTime.Now.Year} - {Application.companyName}. All rights reserved.";
            WorldSystem.Hour = Random.Range(1, 24);
            MoveCam.Play("Audi R8 Home Scene");
            MoveCam.speed = 0.1f;
            this.Colors();
        }
        private void Update()
        {
            var AnyInput = Input.anyKey;
            if (AnyInput)
            {
                Scene(1);
            }
        }
        public void Scene(int index)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(index);
        }
        void Colors()
        {
            foreach(var ColorCar in ChangeColorCar)
            {
                var red = Random.Range(0, 255);
                var green = Random.Range(0, 255);
                var blue = Random.Range(0, 255);
                ColorCar.color = new Color32((byte)red, (byte)green, (byte)blue, 255);
            }
        }
    }
}