using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CMFramework.Base
{
    public class CMActor : CMObject
    {
        HashSet<CMComponent> set_ownComponent = new();
        List<CMComponent> list_instanceComponent = new();

        protected virtual void Init()
        {

        }

        protected virtual void Update()
        {

        }

        protected virtual void Destroy()
        {

        }
    }
}
