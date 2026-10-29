
using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class Garage : EditorWindow
    {
 
        public Mouse.MouseGarage MouseGarage = new Mouse.MouseGarage();
        [MenuItem("Engine/Garage")]
        static void DoIt()
        {
            GetWindow<Garage>("Garage");
        }
    
     
      
    }
}