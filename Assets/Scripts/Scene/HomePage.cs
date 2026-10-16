using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Scene
{
    public class HomePage : MonoBehaviour
    {
        [Header("Game Object Scene")]
        public TMPro.TextMeshProUGUI Season;
        public TMPro.TextMeshProUGUI Title;
        public TMPro.TextMeshProUGUI Version;
        [Header("Season Data")]
        public string _Season;
        private void Start()
        {
            SetData();
        }
        void SetData()
        {
            Season.text = _Season;
            byte Red = byte.Parse(Random.Range(0, 255).ToString());
            byte Green = byte.Parse(Random.Range(0, 255).ToString());
            byte Blue = byte.Parse(Random.Range(0, 255).ToString());
            byte Alpha = 255;
            Title.color = new Color32(Red, Green, Blue, Alpha);
            Version.text = $"Builder:{Application.version}";
        }
        private void Update()
        {
            ToTitleScreen();
        }
        void ToTitleScreen()
        {
            var Esc = Input.GetKey(KeyCode.Escape);
            if (Esc)
            {
                SceneManager.LoadScene(0);
            }
        }
        public void ExitApplication()
        {
            Application.Quit();
        }
    }
}