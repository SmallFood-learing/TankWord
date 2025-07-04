using System;
using UnityEngine;
using UnityEngine.UI;

public class AndroidMemoryInfo : MonoBehaviour
{
    public Text Tex;
    DateTime tempTiem;
    int temp_c=0;
    void Start()
    {
        tempTiem = DateTime.Now;
        // 获取 Android 内存信息
        string memoryInfo = GetMemoryInfo();
        Debug.Log("Android 内存信息: " + memoryInfo);
        
        string appMemoryUsage = GetAppMemoryUsage();
        Debug.Log("Android 应用内存使用情况: " + appMemoryUsage);
    }


    private void Update()
    {
        if( DateTime.Compare(tempTiem, DateTime.Now) < 0)
        {
            temp_c++;
            string memoryInfo = GetMemoryInfo();
            //          Debug.Log(DateTime.Now.ToString("ss:ffff")+"Android 内存信息: " + GetMemoryInfo());
            Tex.text = temp_c.ToString();
                     string appMemoryUsage = GetAppMemoryUsage();
            //            Debug.Log(DateTime.Now.ToString("ss:ffff") + "Android 应用内存使用情况: " + GetAppMemoryUsage());
            Tex.text += "内存信息:" + memoryInfo + "\n应用内存使用情况:" + appMemoryUsage;
            tempTiem = DateTime.Now.AddSeconds(5);
        }
    }
    private string GetMemoryInfo()
    {
        using (AndroidJavaClass memoryUtils = new AndroidJavaClass("com.example.memoryutilsplugin.MemoryUtils"))
        {
            using (AndroidJavaObject context = GetUnityAndroidContext())
            {
                return memoryUtils.CallStatic<string>("getMemoryInfo", context);
            }
        }
    }

    private string GetAppMemoryUsage()
    {
        using (AndroidJavaClass memoryUtils = new AndroidJavaClass("com.example.memoryutilsplugin.MemoryUtils"))
        {
            return memoryUtils.CallStatic<string>("getAppMemoryUsage");
        }
    }

    private AndroidJavaObject GetUnityAndroidContext()
    {
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }
    }
}