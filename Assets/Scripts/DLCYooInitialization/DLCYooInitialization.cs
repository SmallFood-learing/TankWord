using Cysharp.Threading.Tasks;
using System.Collections;
using UnityEngine;
using YooAsset;
using static YooInitialization;

public class DLCYooInitialization : MonoBehaviour
{
    private ResourcePackage thisResPackage;
    //private string _cdnUrl = "https://hotfix-1327111185.cos.ap-shanghai.myqcloud.com";
    private string _cdnUrl = "https://hotfix-1327111185.cos.ap-shanghai.myqcloud.com/CDN/Android/v1.0/AddNewPackage";
    private string _cdnUr2 = "https://hotfix-1321185.cos.ap-shanghai.myqcloud.com/CDN/Android/v1.0/AddNewPackage";
    private string DLCPackageName = "LearnPrefabs";
    private string DLCVersion = "";
    private bool DLCHaveVersion = false;
    private bool useOldVersion = false;
    private bool canEnterGame = true;
    private string rootPath = "";
    public void S_tart()
    {
        // YooAssets.Initialize();
        Initialize().Forget();
    }
    public void AAA() 
    {
        Debug.Log("==========脚本加载成功===========");
    }

    /// <summary>
    /// 下载新的包
    /// </summary>
    /// <param name="packageName"></param>
    public void DownLoadNewPckage(string packageName)
    {
        _cdnUrl += "/" + packageName;
        DLCPackageName = packageName;
        DLCVersion = "";
        DLCHaveVersion = false;
        useOldVersion = false;
        canEnterGame = true;
        thisResPackage = null;
        rootPath = Application.persistentDataPath + "/" + YooAssetSettingsData.GetDefaultYooFolderName();
        S_tart();
    }


    private async UniTask Initialize()
    {
        await DLCInitializePackage();
        await DLCInitializeVersion();
        //获取到版本
        if (DLCHaveVersion)
        {

            await DLCInitializeManifest();
            //有新版本
            //if (NeedDowner) 
            {
                await DLCCreateDowner();
            }

        }
        if (canEnterGame)
        {
            Debug.Log("资源加载完成");
        }

    }

    private async UniTask DLCInitializePackage()
    {
        if (YooAssets.Initialized)
            YooAssets.Initialize();
        thisResPackage = YooAssets.TryGetPackage(DLCPackageName);
        if (thisResPackage == null)
        {
            thisResPackage = YooAssets.CreatePackage(DLCPackageName);
        }

        var hotParams = new HostPlayModeParameters();
        IRemoteServices remoteServer = new RemoteServices(_cdnUrl, _cdnUrl);
        //IRemoteServices remoteServer = new RemoteServices(_cdnUr2, _cdnUr2);
        // hotParams.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServer,packageRoot:"");
#if UNITY_EDITOR
        hotParams.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(
           remoteServices: remoteServer
           ,packageRoot:Application.dataPath.Replace("Assets","")+ @"yoo\LearnPrefabs"
       );
#else
 hotParams.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(
           remoteServices: remoteServer
           ,packageRoot: rootPath
       );
#endif
        //Debug.Log("rootFile:"+hotParams.CacheFileSystemParameters.PackageRoot);
        // Debug.Log("fileClass:"+hotParams.CacheFileSystemParameters.FileSystemClass);
        var hotOperation = thisResPackage.InitializeAsync(hotParams);
        await hotOperation;
        while (!hotOperation.IsDone)
        {
            await UniTask.WaitForFixedUpdate();
        }
    }


    private async UniTask DLCInitializeVersion()
    {

        var PackageVersion = thisResPackage.RequestPackageVersionAsync();

        await PackageVersion;
        while (!PackageVersion.IsDone)
        {
            await UniTask.WaitForFixedUpdate();
        }
        DLCVersion = PackageVersion.PackageVersion;
        if (string.IsNullOrEmpty(DLCVersion))
        {
            DLCVersion = RecordPackageVersion.Intance.GetVersion(DLCPackageName);
            if (!string.IsNullOrEmpty(DLCVersion))
            {
                DLCHaveVersion = true;
            }
            useOldVersion = true;
        }
        else
        {
            RecordPackageVersion.Intance.SetData(DLCPackageName, DLCVersion);
            DLCHaveVersion = true;
        }
        Debug.Log("---------------:" + DLCVersion);
    }

    private async UniTask DLCInitializeManifest()
    {
        var PackageUpdate = thisResPackage.UpdatePackageManifestAsync(DLCVersion);

        await PackageUpdate;
        while (!PackageUpdate.IsDone)
        {
            await UniTask.WaitForFixedUpdate();
        }
    }

    private async UniTask DLCCreateDowner()
    {
        try
        {
            int downloadingMaxNum = 10;
            int failedTryAgain = 3;
            var downloader = thisResPackage.CreateResourceDownloader(downloadingMaxNum, failedTryAgain);
            if (downloader.TotalDownloadCount == 0)
            {
                Debug.Log("没有要更新的资源");
                return;
            }
            else
            {
                if (useOldVersion)
                {
                    canEnterGame = false;
                    Debug.Log("资源缺失，请玩家连接网络下载资源");
                    return;
                }
            }
            downloader.BeginDownload();
            //downloader.DownloadFinishCallback(DownloaderFinishData finish)=>{ fini};
            downloader.DownloadUpdateCallback += DownUpdate;
            downloader.DownloadFinishCallback += DownFinish;
            await downloader;
            while (!downloader.IsDone)
            {
                // Debug.Log("-------------下载：" + downloader.Progress);
                //downloader.download
                await UniTask.WaitForFixedUpdate();
            }

            Debug.Log("下载器下载结束");
        }
        catch (System.Exception ex)
        {
            Debug.LogError(DLCPackageName + "资源下载出错：" + ex.ToString());
        }
    }



    private void DownUpdate(DownloadUpdateData downloadUpdateData)
    {
        Debug.Log("下载进度：" + downloadUpdateData.Progress);
    }
    private void DownFinish(DownloaderFinishData downloaderFinishData)
    {
        Debug.Log("下载完成：" + downloaderFinishData.PackageName);
    }

    public void TestCreate()
    {
        var DLCPackage = YooAssets.TryGetPackage(DLCPackageName);
        if (DLCPackage == null)
        {
            DLCPackage = YooAssets.CreatePackage(DLCPackageName);
        }
        DLCPackage.LoadAssetAsync<GameObject>("Assets/ArtIcon/Prefab/Image.prefab").Completed += (obj) =>
          {
              Instantiate(obj.AssetObject);
            //    obj.Release();
        };

    }

    //IEnumerator Start()
    //{
    //    // 1. 创建DLC专属资源包
    //    _dlcPackage = YooAssets.CreatePackage("DLC_Package");

    //    // 2. 初始化远程模式
    //    var initParams = new HostPlayModeParameters();
    //    //initParams.RemoteServices = new RemoteServices(_cdnUrl, _cdnUrl);
    //    IRemoteServices remoteServices = new RemoteServices(_cdnUrl, _cdnUrl);
    //    initParams.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices);
    //    var initOperation = _dlcPackage.InitializeAsync(initParams);
    //    yield return initOperation;

    //    // 3. 获取远程版本号
    //    var versionOperation = _dlcPackage.RequestPackageVersionAsync();
    //    yield return versionOperation;
    //    string remoteVersion = versionOperation.PackageVersion;

    //    // 4. 更新资源清单
    //    var manifestOperation = _dlcPackage.UpdatePackageManifestAsync(remoteVersion);
    //    yield return manifestOperation;

    //    // 5. 创建下载器并检测差异
    //    var downloader = _dlcPackage.CreateResourceDownloader(10, 3, 60);
    //    if (downloader.TotalDownloadCount > 0)
    //    {
    //        // 显示下载进度
    //        downloader.DownloadUpdateCallback = (DownloadUpdateData downloadUpdateData) =>
    //        {
    //            Debug.Log($"下载进度: {downloadUpdateData.Progress}");
    //        };

    //        // 开始下载
    //        yield return downloader;

    //        if (downloader.Status == EOperationStatus.Succeed)
    //            Debug.Log("DLC资源下载完成");
    //        else
    //            Debug.LogError($"下载失败: {downloader.Error}");
    //    }

    //    // 6. 加载DLC资源示例

    //}

}
