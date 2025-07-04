using UnityEditor;
using UnityEngine;
using System.IO;

public class AdvancedFolderMover : MonoBehaviour
{
   // [MenuItem("Tools/Move Folder with References")]
    static void MoveFolderWithReferences()
    {
        string sourcePath = @"Assets\Art_ActorResources\MonsterAnimation\CastleGuardian002_Body_000"; // 源文件夹（注意拼写检查！）C:\Users\FQOffice\Desktop\learing\GetAPK2\Assets\Art_ActorResources\MonsterAnimation\CastleGuardian002_Body_000
        string targetPath = @"Assets\Art_ActorResources\Monster\CastleGuardian002"; // 目标文件夹C:\Users\FQOffice\Desktop\learing\GetAPK2\Assets\Art_ActorResources\Monster\CastleGuardian002

        if (!AssetDatabase.IsValidFolder(sourcePath))
        {
            Debug.LogError($"源文件夹不存在: {sourcePath}");
            return;
        }

        // 递归移动主方法
        MoveFolderRecursive(sourcePath, targetPath);

        AssetDatabase.Refresh();
        Debug.Log("移动完成！请检查材质引用");
    }

    static void MoveFolderRecursive(string source, string target)
    {
        // 创建目标文件夹（保留目录结构）
        Directory.CreateDirectory(target);

        // 移动所有文件（包括.meta）
        foreach (string file in Directory.GetFiles(source))
        {
            if (!file.EndsWith(".meta"))
            {
                string fileName = Path.GetFileName(file);
                string newFilePath = Path.Combine(target, fileName);

                // 关键操作：使用AssetDatabase移动资源
                string error = AssetDatabase.MoveAsset(file, newFilePath);
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.LogError($"移动失败: {file} -> {newFilePath}\n错误: {error}");
                }
            }
        }

        // 递归处理子文件夹
        foreach (string dir in Directory.GetDirectories(source))
        {
            string dirName = Path.GetFileName(dir);
            MoveFolderRecursive(
                Path.Combine(source, dirName),
                Path.Combine(target, dirName)
            );
        }
    }
}