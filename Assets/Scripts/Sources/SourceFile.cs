using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Sources
{
    public class SourceFile : MonoBehaviour
    {
        public string[] File = new string[]
        {
            @$"C:\Users\{System.Environment.UserName}\Documents\{Application.companyName}\{Application.productName}\Money.{Application.productName}"
        };
        public string Folder = @$"C:\Users\{System.Environment.UserName}\Documents\{Application.companyName}\{Application.productName}";
    }
}