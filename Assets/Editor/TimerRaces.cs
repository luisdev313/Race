using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class TimerRaces : EditorWindow
    {
        public Mouse.MouseTimer MouseGarage = new Mouse.MouseTimer();
        [MenuItem("Engine/Mouse Timer")]
        static void DoIt()
        {
            GetWindow<TimerRaces>("Mouse Timer");
        }
    }
}