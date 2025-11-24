using CMFramework.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CMFramework.Gameplay
{
    public class CMInstance : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
            Init();
        }

        private void Init()
        {
            SceneUtility.AddToDontDestroyOnLoad(gameObject);
        }
    }
}
