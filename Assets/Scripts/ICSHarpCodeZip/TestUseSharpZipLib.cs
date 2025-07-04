using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib;
using System;
using System.IO;
using UnityEngine;
using System.Runtime.Serialization;
using System.Text;

[Serializable]
public class TestUseSharpZipLib : SharpZipBaseException, ISerializable
{

    /// <summary>
    /// 压缩包解压示例
    /// </summary>
    public static void eg_DecompressingPackage()
    {
        //UnzipFile(Application.persistentDataPath+ "\\json.zip", Application.persistentDataPath + "//", null, new UnzipCallback());
        Debug.Log("压缩包路径：" + Application.persistentDataPath + "//Json.zip");
        TestUnZipFile(Application.persistentDataPath + "//Json.zip", Application.persistentDataPath + "//",Encoding.UTF8);
    }

    /// <summary>
    /// 创建压缩包示例
    /// </summary>
    public static void eg_CreateZips()
    {
        Debug.Log("压缩文件");
        Zip(new string[]
        {
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Skill_client_missile_down.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\item.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\monster.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\map.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\job_Level_up.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Audio_monster.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Audio.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\All_add_dot.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Need_conditions.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\item_tag_type_b.json",
            @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\buff.json"

        }, @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Json.zip");
    }



    #region 压缩包解压方法实现
    /// <summary>
    /// 解压文件实现方法
    /// </summary>
    /// <param name="zipPath">压缩包位置：Application.persistentDataPath + "//Json.zip"</param>
    /// <param name="outPath">解压到：Application.persistentDataPath + "//"</param>
    /// <param name="Zipencoding">压缩包编码格式：Encoding.UTF8</param>
    public static void TestUnZipFile(string zipPath, string outPath, Encoding Zipencoding)
    {
        Debug.Log("zipPath:" + zipPath);
        Debug.Log("outPath:" + outPath);
        if (!File.Exists(zipPath))
        {
            Debug.LogError("没有此文件路径：" + zipPath);
            return;
        }
        try
        {
            int i = 0;
            int k = 0;
            //压缩包的编码格式
            //Encoding gbk = Encoding.GetEncoding("utf-8");
            Encoding gbk = Zipencoding;
            ZipConstants.DefaultCodePage = gbk.CodePage;
            using (ZipInputStream stream = new ZipInputStream(File.OpenRead(zipPath)))
            {
                Debug.Log("打开压缩包");
                ZipEntry theEntry;
                while ((theEntry = stream.GetNextEntry()) != null)
                {
                    Debug.Log(++i);
                    // Debug.Log ("theEntry.Name：" + theEntry.Name);
                    string fileName = Path.GetFileName(theEntry.Name);
                    // Debug.Log ("fileName：" + fileName);
                    string filePath = Path.Combine(outPath, theEntry.Name);
                    // Debug.Log ("filePath:" + filePath);
                    string directoryName = Path.GetDirectoryName(filePath);
                    // Debug.Log ("directoryName：" + directoryName);

                    // 创建压缩文件中文件的位置
                    if (directoryName.Length > 0)
                    {
                        Directory.CreateDirectory(directoryName);
                    }
                    if (fileName != string.Empty)
                    {
                        try
                        {
                            Debug.Log("json文件路径：" + Application.persistentDataPath + filePath);
                            using (FileStream streamWriter = File.Create(Application.persistentDataPath + filePath))
                            {
                                int size = 2048;
                                byte[] data = new byte[2048];
                                while (true)
                                {
                                    size = stream.Read(data, 0, data.Length);
                                    if (size > 0)
                                    {
                                        streamWriter.Write(data, 0, size);
                                    }
                                    else
                                    {
                                        // Debug.Log (theEntry.Name+"解压完成！");
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.Log("创建json文件报错：" + ex.ToString());
                            throw;
                        }

                    }
                }
                Debug.Log("解压完成！");
            }
        }
        catch (Exception)
        {
            Debug.Log("操作失败");
            throw;
        }

    }
    #endregion

    #region 创建压缩文件实现方法
    /// <summary>
    /// 压缩文件和文件夹
    /// </summary>
    /// <param name="_fileOrDirectoryArray">文件夹路径和文件名： @"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Skill_client_missile_down.json"</param>
    /// <param name="_outputPathName">压缩后的输出路径文件名：@"C:\Users\FQOffice\Desktop\3D_Test_Apk\Json\Json.zip"</param>
    /// <param name="_password">压缩密码</param>
    /// <param name="_zipCallback">ZipCallback对象，负责回调</param>
    /// <param name="encoding">压缩包编码格式，默认为Encoding.UTF8</param>
    /// <returns></returns>
    public static bool Zip(string[] _fileOrDirectoryArray, string _outputPathName,Encoding encoding=null, string _password = null, ZipCallback _zipCallback = null)
    {
        if ((null == _fileOrDirectoryArray) || string.IsNullOrEmpty(_outputPathName))
        {
            if (null != _zipCallback)
                _zipCallback.OnFinished(false);

            return false;
        }
        if (encoding == null) 
        {
            encoding = Encoding.UTF8;
        }


        ZipOutputStream zipOutputStream = new ZipOutputStream((new StreamWriter(_outputPathName, false, encoding)).BaseStream);
        zipOutputStream.SetLevel(6);    // 压缩质量和压缩速度的平衡点
        if (!string.IsNullOrEmpty(_password))
            zipOutputStream.Password = _password;

        for (int index = 0; index < _fileOrDirectoryArray.Length; ++index)
        {
            bool result = false;
            string fileOrDirectory = _fileOrDirectoryArray[index];
            if (Directory.Exists(fileOrDirectory))
                result = ZipDirectory(fileOrDirectory, string.Empty, zipOutputStream, _zipCallback);
            else if (File.Exists(fileOrDirectory))
                result = ZipFile(fileOrDirectory, string.Empty, zipOutputStream, _zipCallback);

            if (!result)
            {
                if (null != _zipCallback)
                    _zipCallback.OnFinished(false);

                return false;
            }
        }

        zipOutputStream.Finish();
        zipOutputStream.Close();

        if (null != _zipCallback)
            _zipCallback.OnFinished(true);

        return true;
    }

    /// <summary>
    /// 压缩文件夹
    /// </summary>
    /// <param name="_path">要压缩的文件夹</param>
    /// <param name="_parentRelPath">要压缩的文件夹的父相对文件夹</param>
    /// <param name="_zipOutputStream">压缩输出流</param>
    /// <param name="_zipCallback">ZipCallback对象，负责回调</param>
    /// <returns></returns>
    static bool ZipDirectory(string _path, string _parentRelPath, ZipOutputStream _zipOutputStream, ZipCallback _zipCallback = null)
    {
        ZipEntry entry = null;
        try
        {
            string entryName = Path.Combine(_parentRelPath, Path.GetFileName(_path) + '/');
            entry = new ZipEntry(entryName);
            entry.DateTime = System.DateTime.Now;
            entry.Size = 0;

            if ((null != _zipCallback) && !_zipCallback.OnPreZip(entry))
                return true;    // 过滤

            _zipOutputStream.PutNextEntry(entry);
            _zipOutputStream.Flush();

            string[] files = Directory.GetFiles(_path);
            for (int index = 0; index < files.Length; ++index)
            {
                // 排除Unity中可能的 .meta 文件
                if (files[index].EndsWith(".meta") == true)
                {
                    Debug.LogWarning(files[index] + " not to zip");
                    continue;
                }

                ZipFile(files[index], Path.Combine(_parentRelPath, Path.GetFileName(_path)), _zipOutputStream, _zipCallback);
            }
        }
        catch (System.Exception _e)
        {
            Debug.LogError("[ZipUtility.ZipDirectory]: " + _e.ToString());
            return false;
        }

        string[] directories = Directory.GetDirectories(_path);
        for (int index = 0; index < directories.Length; ++index)
        {
            if (!ZipDirectory(directories[index], Path.Combine(_parentRelPath, Path.GetFileName(_path)), _zipOutputStream, _zipCallback))
            {
                return false;
            }
        }

        if (null != _zipCallback)
            _zipCallback.OnPostZip(entry);

        return true;
    }

    /// <summary>
    /// 压缩文件
    /// </summary>
    /// <param name="_filePathName">文件路径名</param>
    /// <param name="_parentRelPath">要压缩的文件的父相对文件夹</param>
    /// <param name="_zipOutputStream">压缩输出流</param>
    /// <param name="_zipCallback">ZipCallback对象，负责回调</param>
    /// <returns></returns>
    static bool ZipFile(string _filePathName, string _parentRelPath, ZipOutputStream _zipOutputStream, ZipCallback _zipCallback = null)
    {

        //Crc32 crc32 = new Crc32();
        ZipEntry entry = null;
        FileStream fileStream = null;
        try
        {
            string entryName = _parentRelPath + '/' + Path.GetFileName(_filePathName);
            entry = new ZipEntry(entryName);
            entry.DateTime = System.DateTime.Now;

            if ((null != _zipCallback) && !_zipCallback.OnPreZip(entry))
                return true;    // 过滤

            fileStream = File.OpenRead(_filePathName);
            byte[] buffer = new byte[fileStream.Length];
            fileStream.Read(buffer, 0, buffer.Length);
            fileStream.Close();

            entry.Size = buffer.Length;

            //crc32.Reset();
            //crc32.Update(buffer);
            //entry.Crc = crc32.Value;

            _zipOutputStream.PutNextEntry(entry);
            _zipOutputStream.Write(buffer, 0, buffer.Length);
        }
        catch (System.Exception _e)
        {
            Debug.LogError("[ZipUtility.ZipFile]: " + _e.ToString());
            return false;
        }
        finally
        {
            if (null != fileStream)
            {
                fileStream.Close();
                fileStream.Dispose();
            }
        }

        if (null != _zipCallback)
            _zipCallback.OnPostZip(entry);

        return true;
    }
    #endregion
}
public class ZipCallback : ZipWrapper.ZipCallback
{
    public override bool OnPreZip(ZipEntry _entry)
    {
        Debug.Log("OnPreZip Name： " + _entry.Name);
        Debug.Log("OnPreZip IsFile：" + _entry.IsFile);
        return base.OnPreZip(_entry);
    }

    public override void OnPostZip(ZipEntry _entry)
    {
        Debug.Log("OnPostZip Name： " + _entry.Name);
    }

    public override void OnFinished(bool _result)
    {
        Debug.Log("OnZipFinished _result： " + _result);
    }

}

public class UnzipCallback : ZipWrapper.UnzipCallback
{
    public override bool OnPreUnzip(ZipEntry _entry)
    {
        Debug.Log("OnPreUnzip Name： " + _entry.Name);
        Debug.Log("OnPreUnzip IsFile：" + _entry.IsFile);
        return base.OnPreUnzip(_entry);
    }

    public override void OnPostUnzip(ZipEntry _entry)
    {
        Debug.Log("OnPostUnzip Name： " + _entry.Name);
        base.OnPostUnzip(_entry);
    }

    public override void OnFinished(bool _result)
    {
        Debug.Log("OnUnZipFinished _result： " + _result);
        base.OnFinished(_result);
    }
}


public class ZipWrapper : MonoBehaviour
{
    #region ZipCallback
    public abstract class ZipCallback
    {
        /// <summary>
        /// 压缩单个文件或文件夹前执行的回调
        /// </summary>
        /// <param name="_entry"></param>
        /// <returns>如果返回true，则压缩文件或文件夹，反之则不压缩文件或文件夹</returns>
        public virtual bool OnPreZip(ZipEntry _entry)
        {
            return true;
        }

        /// <summary>
        /// 压缩单个文件或文件夹后执行的回调
        /// </summary>
        /// <param name="_entry"></param>
        public virtual void OnPostZip(ZipEntry _entry) { }

        /// <summary>
        /// 压缩执行完毕后的回调
        /// </summary>
        /// <param name="_result">true表示压缩成功，false表示压缩失败</param>
        public virtual void OnFinished(bool _result) { }
    }
    #endregion
    #region UnzipCallback
    public abstract class UnzipCallback
    {
        /// <summary>
        /// 解压单个文件或文件夹前执行的回调
        /// </summary>
        /// <param name="_entry"></param>
        /// <returns>如果返回true，则压缩文件或文件夹，反之则不压缩文件或文件夹</returns>
        public virtual bool OnPreUnzip(ZipEntry _entry)
        {
            return true;
        }

        /// <summary>
        /// 解压单个文件或文件夹后执行的回调
        /// </summary>
        /// <param name="_entry"></param>
        public virtual void OnPostUnzip(ZipEntry _entry) { }

        /// <summary>
        /// 解压执行完毕后的回调
        /// </summary>
        /// <param name="_result">true表示解压成功，false表示解压失败</param>
        public virtual void OnFinished(bool _result) { }
    }
}
#endregion

