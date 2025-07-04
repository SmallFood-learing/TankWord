using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using YooAsset;

public class RecordPackageVersion : MonoBehaviour
{
    /// <summary>
    /// 记录包信息key:包名，value:包版本
    /// </summary>
    [SerializeField]
     Dictionary<string, string> dic_savedNews ;


     string filePath ="";
    private static RecordPackageVersion recordPackageVersion;
    public static RecordPackageVersion Intance { get { return recordPackageVersion; } }
    private void Awake()
    {
        if (recordPackageVersion == null) 
        {
            recordPackageVersion = this;
        }
    
        if (dic_savedNews == null) 
        {
            dic_savedNews = new Dictionary<string, string>();
        }
        
        filePath =Path.Combine(Application.persistentDataPath, YooAssetSettingsData.GetDefaultYooFolderName(), "PackageNews.json");
        if (!Directory.Exists(Path.Combine(Application.persistentDataPath, YooAssetSettingsData.GetDefaultYooFolderName()))) 
        {
            Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, YooAssetSettingsData.GetDefaultYooFolderName()));
        }
        //Debug.Log("------------------------:" + filePath);
        LoadJson(filePath);
        DontDestroyOnLoad(this);
    }
    /// <summary>
    /// 设置包信息
    /// </summary>
    /// <param name="packageName"></param>
    /// <param name="packageVersion"></param>
    public  void SetData(string packageName,string packageVersion) 
    {
        if (dic_savedNews == null)
        {
            dic_savedNews.Add(packageName, packageVersion);
        }
        else 
        {
            dic_savedNews[packageName] = packageVersion;
        }
        
        SaveJson(filePath);
    }

    /// <summary>
    /// 获取包版本
    /// </summary>
    /// <param name="packageName"></param>
    /// <returns></returns>
    public  string GetVersion(string packageName) 
    {
        string tempversion = "";
        dic_savedNews.TryGetValue(packageName, out tempversion);
        return tempversion;
    }

    /// <summary>
    /// 加载指定路径的json
    /// </summary>
    /// <param name="filePath"></param>
    private void LoadJson(string filePath) 
    {
        if (!File.Exists(filePath)) 
        {
            File.Create(filePath);
            return;
        }
        string tempNews= ReadFileStream(filePath);
        dic_savedNews= JsonConvert.DeserializeObject<Dictionary<string, string>>(tempNews);
    }
    
    /// <summary>
    /// 加载指定路径的json
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="Tvalue"></typeparam>
    /// <param name="filePath">地点</param>
    /// <param name="dic_GetDate"></param>
    /// <returns>反序列化为字典类型</returns>
    public static Dictionary<TKey, Tvalue> LoadJson<TKey,Tvalue>(string filePath) 
    {
        if (!File.Exists(filePath)) 
        {
            File.Create(filePath);
            return null;
        }
        string tempNews= StaticReadFileStream(filePath);
        return JsonConvert.DeserializeObject<Dictionary<TKey, Tvalue>>(tempNews);
    }
    
    /// <summary>
    /// 加载指定路径的json
    /// </summary>
    /// <typeparam name="Tvalue"></typeparam>
    /// <param name="filePath"></param>
    /// <returns>反序列化为list类型</returns>
    public static List<Tvalue> LoadJson<Tvalue>(string filePath) 
    {
        if (!File.Exists(filePath)) 
        {
            File.Create(filePath);
            return null; 
        }
        string tempNews= StaticReadFileStream(filePath);
        return JsonConvert.DeserializeObject<List<Tvalue>>(tempNews);
    }

    /// <summary>
    /// 将数据存储到指定路径的json文件
    /// </summary>
    /// <param name="filePath"></param>
    private  void SaveJson(string filePath) 
    {
        var tempJson=JsonConvert.SerializeObject(dic_savedNews);
        File.WriteAllText(filePath, tempJson);
    }


    /// <summary>
    /// 将数据存储到指定路径的json文件
    /// </summary>
    /// <typeparam name="Tkey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="filePath">指定路径</param>
    /// <param name="dic_Savedate">泛型字典类型的数据</param>
    public static void SaveJson<Tkey,TValue>(string filePath,Dictionary<Tkey,TValue> dic_Savedate) 
    {
        var tempJson=JsonConvert.SerializeObject(dic_Savedate);
        File.WriteAllText(filePath, tempJson);
    }

    /// <summary>
    /// 将数据存储到指定路径的json文件
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="filePath">指定路径</param>
    /// <param name="lis_Savedate">泛型list类型的数据</param>
    public static void SaveJson<TValue>(string filePath,List<TValue> lis_Savedate) 
    {
        var tempJson=JsonConvert.SerializeObject(lis_Savedate);
        File.WriteAllText(filePath, tempJson);
    }



    /// <summary>
    /// 读取本地文件全读取
    /// </summary>
    /// <param name="url"> Application.persistentDataPath + "//" + "Skill.json"</param>
    /// <returns></returns>
    private string ReadFileStream(string url)
    {
        FileStream tempfile = new FileStream(url, FileMode.Open, FileAccess.Read);
        StreamReader tempreader = new StreamReader(tempfile);
        return tempreader.ReadToEnd();
    }
    
    /// <summary>
    /// 读取本地文件全读取
    /// </summary>
    /// <param name="url"> Application.persistentDataPath + "//" + "Skill.json"</param>
    /// <returns></returns>
    private static string StaticReadFileStream(string url)
    {
        FileStream tempfile = new FileStream(url, FileMode.Open, FileAccess.Read);
        StreamReader tempreader = new StreamReader(tempfile);
        string tempData = tempreader.ReadToEnd();
        tempfile.Close();
        tempreader.Close();
        return tempData;
    }

    //[MenuItem("Tools/tes")]
    public static void teps()
    {
        Dictionary<string, string> dic_savedNew_s;
        string file_path = Path.Combine(Application.persistentDataPath, "PackageNews.json");
        if (!File.Exists(file_path))
        {
            File.Create(file_path);
            return;
        }
        FileStream tempfile = new FileStream(file_path, FileMode.Open, FileAccess.Read);
        StreamReader tempreader = new StreamReader(tempfile);
        string tempNews = tempreader.ReadToEnd();
        tempreader.Close();
        tempfile.Close();
        dic_savedNew_s = JsonConvert.DeserializeObject<Dictionary<string, string>>(tempNews);
        dic_savedNew_s.Add("A", "1");
        dic_savedNew_s.Add("AB", "12");
        dic_savedNew_s.Add("AC", "13");


        var tempJson = JsonConvert.SerializeObject(dic_savedNew_s);
        File.WriteAllText(file_path, tempJson);
    }
}
