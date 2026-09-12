using Assets.ObjectRespwanSystem.Scripts.Create_Tree;
using System.Collections;
using UnityEngine;

namespace Assets.ObjectRespwanSystem.Scripts.Manager
{
    public class ManagerRespwanSystem : MonoBehaviour
    {
        public Object[] Objects;
        public bool isRespwan;
        private void Start()
        {
            int a;
            int b = Objects.Length;
            for (a = 0; a < b; a++)
            {
                var Source= GameObject.FindObjectsOfType<GameObject>();
                int c, d = Source.Length;
                for (c = 0; c < d; c++)
                {
                    if (Source[c].name == Objects[a].name)
                    {
                        var ValidRespwan = Source[c].GetComponent<RespwanTree>();
                        if (ValidRespwan.IsRespwan == false)
                        {
                            var obj = Instantiate(Objects[a]) as GameObject;
                            obj.name = Objects[a].name;
                        }
                   
                    }
                    else
                    {
                        if (isRespwan ==false)
                        {
                            var obj = Instantiate(Objects[a]) as GameObject;
                            obj.name = Objects[a].name;
                            isRespwan = true;
                        }
                    }
                }
              
                if (a == Objects.Length - 1)
                {
                    Destroy(this.gameObject);
                }
            }
        
        }
    }
}