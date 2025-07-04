using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using HybridCLR.Editor.Commands;
using HybridCLR.Editor;
using YooAsset.Editor;
using System.IO;
using Newtonsoft.Json;
using HybridCLR.Editor.Settings;
using UnityEditorInternal;

public class AotCreateTool : MonoBehaviour
{
    static  string yooAotSaveGroup = "Aot";
    static string yooHotAotSaveGroup = "HotAot";


    static string FileSuffix = ".bytes";


    [MenuItem("HybridCLR/Generate/YooAsset使用All")]
    public static void CreateAotFile() 
    {
        //生成aot裁切文件
        PrebuildCommand.GenerateAll();
        //hybridCLR的aot生成地址
        var CLR_AotPath = SettingsUtil.GetAssembliesPostIl2CppStripDir(EditorUserBuildSettings.activeBuildTarget);
        Debug.Log("-----CLR_AotPath:" + CLR_AotPath);
        //yooAsset保存aot文件的路径
        var yooAotPath = "";
        foreach (var item in AssetBundleCollectorSettingData.Setting.Packages)
        {
            foreach (var item_ in item.Groups)
            {
                if (item_.GroupName == yooAotSaveGroup) 
                {
                    foreach (var _item in item_.Collectors)
                    {
                        yooAotPath = _item.CollectPath;
                    }
                }
            }
        }
        Debug.Log("-------yooAotPath:" + yooAotPath);
        //需要的几个补充aot
        List<string> lis_aot = new List<string>();
        foreach (var item in AOTGenericReferences.PatchedAOTAssemblyList)
        {
            Debug.Log("-------------AotDllName:" + item);
            lis_aot.Add(item);
            if (File.Exists(Path.Combine(CLR_AotPath, item))) 
            {
                File.WriteAllBytes(Path.Combine(yooAotPath, item + FileSuffix),File.ReadAllBytes(Path.Combine(CLR_AotPath, item)));
                continue;
            }
        }

        File.WriteAllText(Path.Combine(yooAotPath, "AOTDLLList.txt"), JsonConvert.SerializeObject(lis_aot));
        AssetDatabase.Refresh();
    }



    [MenuItem("HybridCLR/CompileDll/YooAsset生成HotAot")]
    public static void CreateHotAotFile()
    {
        var tempCLRSetting= HybridCLRSettings.LoadOrCreate();
        SerializedObject serialized = new SerializedObject(tempCLRSetting);
        var hotAssemblys= serialized.FindProperty("hotUpdateAssemblyDefinitions");

        List<string> lis_hotAot = new List<string>();

        foreach (SerializedProperty item in hotAssemblys)
        {
            AssemblyDefinitionAsset assembly =(AssemblyDefinitionAsset) item.objectReferenceValue;
            lis_hotAot.Add(assembly.name + ".dll");
        }
        //CLR生成的热更程序集位置
        var CLRHotAotPath = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(EditorUserBuildSettings.activeBuildTarget);

        var yooHotAotPath = "";
        foreach (var item in AssetBundleCollectorSettingData.Setting.Packages)
        {
            foreach (var item_ in item.Groups)
            {
                if (item_.GroupName == yooHotAotSaveGroup) 
                {
                    foreach (var _item in item_.Collectors)
                    {
                        yooHotAotPath = _item.CollectPath;
                    }
                }
            }

        }
        foreach (var item in lis_hotAot)
        {
            if (File.Exists(Path.Combine(CLRHotAotPath, item))) 
            {
                File.WriteAllBytes(Path.Combine(yooHotAotPath, item + FileSuffix), File.ReadAllBytes(Path.Combine(CLRHotAotPath, item)));
                continue;
            }
        }

        File.WriteAllText(Path.Combine(yooHotAotPath, "HOTAOTDLLList.txt"), JsonConvert.SerializeObject(lis_hotAot));
        AssetDatabase.Refresh();
    }

}
