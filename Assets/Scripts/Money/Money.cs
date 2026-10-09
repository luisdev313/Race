 
using System.Collections;
using System.IO;
using UnityEngine;

namespace Assets.Scripts.Money
{
    public class Money : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI MoneyText;
        public Animator MoneyAnimation;
        [Range(0, 9999999)]
        public float _Money = 25555;
        private void Start()
        {
            //ImportData();
        }

        // Update is called once per frame
        void Update()
        {
            MoneyText.text = $"{_Money}$";
        }
        public void AddMoney(float Add)
        {
            _Money += Add;
            MoneyAnimation.Play("Add Money");
            SaveData();
        }
        public void DeleteMoney(float Delete)
        {
            _Money -= Delete;
            MoneyAnimation.Play("Delete Money");
            SaveData();
        }
        void SaveData()
        {
            var MoneyData = new MoneySave();
            MoneyData.Money = _Money;
            var ToJson = JsonUtility.ToJson(MoneyData);
            if (Directory.Exists(new Sources.SourceFile().Folder)) 
            {
                File.WriteAllText(new Sources.SourceFile().File[0], ToJson);
            }
            else
            {
                Directory.CreateDirectory(new Sources.SourceFile().Folder);
                File.WriteAllText(new Sources.SourceFile().File[0], ToJson);
            }
        }
        void ImportData()
        {
            var Source = new Sources.SourceFile().File[0];
            if (File.Exists(Source))
            {
                var read = JsonUtility.FromJson<MoneySave>(Source);
                _Money = read.Money;
            }
        }
    }
}
public class MoneySave
{
    public float Money;
}