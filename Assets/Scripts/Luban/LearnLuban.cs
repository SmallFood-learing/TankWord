
using Luban;
using SimpleJSON;
using System.IO;
using UnityEngine;
public class LearnLuban : MonoBehaviour
{
    static string  gameConfDir = Application.streamingAssetsPath + "/Luban";// 替换为gen.bat中outputDataDir指向的目录
    public void UseJsonLoad()
    {
       
        var tempTab =new LubanClass.Tables(file => JSON.Parse(File.ReadAllText($"{gameConfDir}/{file}.json")));
        Debug.Log( tempTab.TbItem.DataMap[10001]);//整条数据
        Debug.Log( tempTab.TbItem.DataMap[10001].Price);//具体某个数据
    }


    private void UseSendLoad() 
    {
        var tablesCtor = typeof(LubanClass.Tables).GetConstructors()[0];
        var loaderReturnType = tablesCtor.GetParameters()[0].ParameterType.GetGenericArguments()[1];
        // 根据cfg.Tables的构造函数的Loader的返回值类型决定使用json还是ByteBuf Loader
        System.Delegate loader = loaderReturnType == typeof(ByteBuf) ?
            new System.Func<string, ByteBuf>(LoadByteBuf)
            : (System.Delegate)new System.Func<string, JSONNode>(LoadJson);
        var tables = (LubanClass.Tables)tablesCtor.Invoke(new object[] { loader });

    }
    private static JSONNode LoadJson(string file)
    {
        return JSON.Parse(File.ReadAllText($"{gameConfDir}/{file}.json", System.Text.Encoding.UTF8));
    }

    private static ByteBuf LoadByteBuf(string file)
    {
        return new ByteBuf(File.ReadAllBytes($"{gameConfDir}/{file}.bytes"));
    }
}
