using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestProject : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
#if OFFICIAL
    Debug.Log("当前是官网渠道");
#elif QUICK
    Debug.Log("当前是快克渠道");
#elif DOUYIN
    Debug.Log("当前是抖音渠道");
#endif

    }
}
