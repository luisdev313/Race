using UnityEditor;
using UnityEngine;

namespace Assets.Public_Transportation.Editor.Vehicle.AI { 

public class CarPaint : EditorWindow
{
    public Material[] Car_Paints;
    public GameObject Vehicle;
 
    
    static void DoIt()
    {
       GetWindow<CarPaint>("Car Paint");
    }
    private void OnGUI()
    {
        string[] Name = new string[]
        {
            "Vehicle","Car_Paints"
        };
        new Class_For_All.AddOptions().AddOption(Name, this);
        var btn = GUILayout.Button("Create Paint Car");
        if (btn)
        {
            var Script = Vehicle.AddComponent<Assets.Public_Transportation.Scripts.Cars.AI.CarPaint>();
            Script.Car_Paints = Car_Paints;
 
           
        }
    }
}
}