
using UnityEditor;
using UnityEngine;

namespace Assets.Editor
{
    public class ShopCar : EditorWindow
    {
 
        public Mouse.MouseShop MouseGarage = new Mouse.MouseShop();
        [MenuItem("Engine/ShopCar")]
        static void DoIt()
        {
            GetWindow<ShopCar>("ShopCar");
        }
    
     
      
    }
}