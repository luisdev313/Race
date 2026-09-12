using System;
using System.IO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.Debug
{
    public class ScadaUltimateDebug : EditorWindow
    {
         string TypeAlert = "Bug";
        public string Message;
        static void Open()
        {
            GetWindow<ScadaUltimateDebug>();
        }
        private void OnGUI()
        {
            var cssTitle = new GUIStyle();
            var csstypeAlert = new GUIStyle();
            var cssmesssage  = new GUIStyle();
            cssTitle.alignment = TextAnchor.UpperLeft;
            cssTitle.fontSize = 30;
            cssTitle.normal.textColor = Color.white;
            cssTitle.fontStyle = FontStyle.BoldAndItalic;
            csstypeAlert.alignment = TextAnchor.UpperLeft;
            csstypeAlert.normal.textColor = Color.yellow;
            csstypeAlert.fontSize = 15;
            csstypeAlert.fontStyle = FontStyle.BoldAndItalic;
            csstypeAlert.alignment = TextAnchor.UpperLeft;
            cssmesssage.normal.textColor = Color.red;
            cssmesssage.fontSize = 14;
            cssmesssage.fontStyle = FontStyle.Bold;
            GUILayout.Label("Scada Ultimate Debug", cssTitle);
            GUILayout.Label($"{TypeAlert}", csstypeAlert);
            GUILayout.Label(Message, cssmesssage);
            Log(Message);
        }
        void Log(string Message)
        {
            string format = $"[{DateTime.Now}]{System.Environment.NewLine}Alert Type={TypeAlert}{System.Environment.NewLine}Message={Message}";
            File.AppendAllText("Assets/LogScadaUltimate.txt", format);
        }
    }
}