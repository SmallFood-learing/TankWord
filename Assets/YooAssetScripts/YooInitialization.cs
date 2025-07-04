using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;
using HybridCLR;
using System.Reflection;
using UnityEngine.SceneManagement;

public class YooInitialization : MonoBehaviour
{
    string OriginalPackage = "AotPackage";
    string PackageVersion = "";
    string serverIP = @"https://hotfix-1327111185.cos.ap-shanghai.myqcloud.com";

    ResourcePackage Origianal;

    string FileSuffix = ".bytes";

    /// <summary>
    /// 资源系统运行模式
    /// </summary>
    public EPlayMode PlayMode = EPlayMode.EditorSimulateMode;


    bool successEntryGame = true;

    private void Start()
    {
        InitializeYoo();
    }
    public void InitializeYoo()
    {
        YooAssets.Initialize();

        Origianal = YooAssets.TryGetPackage(OriginalPackage);
        if (Origianal == null)
        {
            Origianal = YooAssets.CreatePackage(OriginalPackage);
        }
        YooAssets.SetDefaultPackage(Origianal);
        InitializYoo().Forget();

    }


    private async UniTask InitializYoo()
    {
        await InitilizePackage();
        await InitializVersion();
        await InitializManifest();
        await CreateDowner();
        await LoadAotDll();
        await LoadHotAotDll();
        await EntryGame();

    }



    /// <summary>
    /// 初始化Package包
    /// </summary>
    /// <returns></returns>
    private async UniTask InitilizePackage()
    {
        try
        {
            //Origianal = YooAssets.TryGetPackage(OriginalPackage);
            //if (Origianal == null)
            //{
            //    Origianal = YooAssets.CreatePackage(OriginalPackage);
            //}
            InitializationOperation initializationOperation = null;
            switch (PlayMode)
            {
                case EPlayMode.EditorSimulateMode:
                    var editorHelper = EditorSimulateModeHelper.SimulateBuild(OriginalPackage);
                    var editorParameters = new EditorSimulateModeParameters();
                    editorParameters.EditorFileSystemParameters = FileSystemParameters.CreateDefaultEditorFileSystemParameters(editorHelper.PackageRootDirectory);
                    initializationOperation = Origianal.InitializeAsync(editorParameters);
                    break;
                case EPlayMode.OfflinePlayMode:
                    var offlineParameters = new OfflinePlayModeParameters();
                    offlineParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
                    initializationOperation = Origianal.InitializeAsync(offlineParameters);
                    break;
                case EPlayMode.HostPlayMode:
                    string defaultHotPath = GetHostServerURL();
                    string fallBackhotPath = GetHostServerURL();
                    Debug.Log("defaultHotPath------:" + defaultHotPath);
                    Debug.Log("fallBackhotPath------:" + fallBackhotPath);
                    IRemoteServices remoteServices = new RemoteServices(defaultHotPath, fallBackhotPath);
                    var hostPlay = new HostPlayModeParameters();
                    ///为BuildinFileSystemParameters变量赋值则以为着这个包为原始资源在StreamingAssets文件夹中会有除ab包外的信息文件
                    ///根据文档所说在打包时会将已生成的ab的信息文件自动生成
                    //hostPlay.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
                    
                    hostPlay.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices);
                    initializationOperation = Origianal.InitializeAsync(hostPlay);
                    break;
                case EPlayMode.WebPlayMode:
#if UNITY_WEBGL && WEIXINMINIGAME && !UNITY_EDITOR
            var createParameters = new WebPlayModeParameters();
			string defaultHostServer = GetHostServerURL();
            string fallbackHostServer = GetHostServerURL();
            string packageRoot = $"{WeChatWASM.WX.env.USER_DATA_PATH}/__GAME_FILE_CACHE"; //注意：如果有子目录，请修改此处！
            IRemoteServices remoteService = new RemoteServices(defaultHostServer, fallbackHostServer);
            createParameters.WebServerFileSystemParameters = WechatFileSystemCreater.CreateFileSystemParameters(packageRoot, remoteService);
            initializationOperation = Origianal.InitializeAsync(createParameters);
#else

                    var webParameters = new WebPlayModeParameters();
                    webParameters.WebServerFileSystemParameters = FileSystemParameters.CreateDefaultWebServerFileSystemParameters();
                    initializationOperation = Origianal.InitializeAsync(webParameters);
#endif
                    break;
                case EPlayMode.CustomPlayMode:
                    break;
                default:
                    break;
            }

            await initializationOperation;
            while (!initializationOperation.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }
        }
        catch (System.Exception ex)
        {
            successEntryGame = false;
            Debug.LogError(OriginalPackage + "初始化包出错：" + ex.ToString());
        }
    }

    /// <summary>
    /// 初始化资源包版本
    /// </summary>
    /// <returns></returns>
    public async UniTask InitializVersion()
    {
        try
        {
            //Origianal = YooAssets.GetPackage(OriginalPackage);
            var packageOperation = Origianal.RequestPackageVersionAsync();
            await packageOperation;
            while (!packageOperation.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }
            if (packageOperation.Status == EOperationStatus.Succeed)
            {
                Debug.Log("资源包版本：" + packageOperation.PackageVersion);
                PackageVersion = packageOperation.PackageVersion;
            }
        }
        catch (System.Exception ex)
        {
            successEntryGame = false;
            Debug.LogError(OriginalPackage + "初始化包版本出错：" + ex.ToString());
        }

    }


    /// <summary>
    /// 初始化资源包的资源清单
    /// </summary>
    /// <returns></returns>
    public async UniTask InitializManifest()
    {
        try
        {
            //Origianal = YooAssets.GetPackage(OriginalPackage);
            var operation = Origianal.UpdatePackageManifestAsync(PackageVersion);
            while (!operation.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }

            //operation.
        }
        catch (System.Exception ex)
        {
            successEntryGame = false;
            Debug.LogError(OriginalPackage + "资源清单初始化出错：" + ex.ToString());
        }

    }

    /// <summary>
    /// 创建资源下载控制器
    /// </summary>
    /// <returns></returns>
    public async UniTask CreateDowner()
    {
        try
        {
            //Origianal = YooAssets.GetPackage(OriginalPackage);
            int downloadingMaxNum = 10;
            int failedTryAgain = 3;
            var downloader = Origianal.CreateResourceDownloader(downloadingMaxNum, failedTryAgain);
            if (downloader.TotalDownloadCount == 0) 
            {
                Debug.Log("没有要更新的资源");
                return;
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
            successEntryGame = false;
            Debug.LogError(OriginalPackage + "资源下载出错：" + ex.ToString());
        }

    }



    public async UniTask LoadAotDll()
    {
        try
        {
            HomologousImageMode mode = HomologousImageMode.SuperSet;
            //var aotCatalog = Origianal.LoadRawFileAsync("Assets/AotResource/Aot/AOTDLLList.txt");
            var aotCatalog = Origianal.LoadAssetAsync<TextAsset>("Assets/AotResource/Aot/AOTDLLList.txt");

            await aotCatalog;
            while (!aotCatalog.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }
            var tempCatalog = aotCatalog.AssetObject as TextAsset;
            //var tempCatalog = aotCatalog.GetRawFileText();
            //Debug.Log("-:::::" + tempCatalog);
            var aotLisDll = JsonConvert.DeserializeObject<List<string>>(tempCatalog.text);
            int aotCount = aotLisDll.Count;
            for (int i = 0; i < aotCount; i++)
            {
                var aot = Origianal.LoadAssetAsync<TextAsset>("Assets/AotResource/Aot/" + aotLisDll[i]+ FileSuffix);
                await aot;
                while (!aot.IsDone)
                {
                    await UniTask.WaitForFixedUpdate();
                }
                var aotData = aot.AssetObject as TextAsset;
                if (aotData != null)
                {
                    LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(aotData.bytes, mode);
                }
            }
        }
        catch (System.Exception ex)
        {
            successEntryGame = false;
            Debug.Log("加载补充aot出错：" + ex.ToString());
            throw;
        }
       
    }


    public async UniTask LoadHotAotDll() 
    {
        try
        {
            var hotAot = Origianal.LoadAssetAsync<TextAsset>("Assets/AotResource/HotAot/HOTAOTDLLList.txt");
            await hotAot;
            while (!hotAot.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }
            var tempAssembly = hotAot.AssetObject as TextAsset;
            //var tempAssembly = hotAot.GetRawFileText();
            var lisAssembly = JsonConvert.DeserializeObject<List<string>>(tempAssembly.text);
            int aotCount = lisAssembly.Count;
            for (int i = 0; i < aotCount; i++)
            {
                var aot = Origianal.LoadAssetAsync<TextAsset>("Assets/AotResource/HotAot/" + lisAssembly[i]+ FileSuffix);
                await aot;
                while (!aot.IsDone)
                {
                    await UniTask.WaitForFixedUpdate();
                }
                Assembly.Load((aot.AssetObject as TextAsset).bytes);
            }
        }
        catch (System.Exception ex)
        {
            successEntryGame = false;
            Debug.Log("加载热更脚本出错：" + ex.ToString());
            throw;
        }
        
    }


    public async UniTask EntryGame()
    {
        try
        {
            var sceneMode = LoadSceneMode.Single;
            var physicsMode = LocalPhysicsMode.None;
            bool suspendLoad = false;
            var scene = Origianal.LoadSceneAsync("Assets/Scenes/Obfuz.unity", sceneMode, physicsMode, suspendLoad);
            await scene;
            while (!scene.IsDone)
            {
                await UniTask.WaitForFixedUpdate();
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("加载场景出错：" + ex.ToString());
            throw;
        }
       
        //scene.ActivateScene();
    }

    private void DownUpdate(DownloadUpdateData downloadUpdateData) 
    {
        Debug.Log("下载进度："+downloadUpdateData.Progress);
    }
    private void DownFinish(DownloaderFinishData downloaderFinishData) 
    {
        Debug.Log("下载完成："+downloaderFinishData.PackageName);
    }






    /// <summary>
    /// 获取资源服务器地址
    /// </summary>
    private string GetHostServerURL()
    {
        //string hostServerIP = "http://10.0.2.2"; //安卓模拟器地址
        string hostServerIP = serverIP;
        string appVersion = "v1.0";

#if UNITY_EDITOR
        if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.Android)
            return $"{hostServerIP}/CDN/Android/{appVersion}/{OriginalPackage}";
        else if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.iOS)
            return $"{hostServerIP}/CDN/IPhone/{appVersion}/{OriginalPackage}";
        else if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.WebGL)
            return $"{hostServerIP}/CDN/WebGL/{appVersion}/{OriginalPackage}";
        else
            return $"{hostServerIP}/CDN/PC/{appVersion}/{OriginalPackage}";
#else
        if (Application.platform == RuntimePlatform.Android)
            return $"{hostServerIP}/CDN/Android/{appVersion}/{OriginalPackage}";
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
            return $"{hostServerIP}/CDN/IPhone/{appVersion}/{OriginalPackage}";
        else if (Application.platform == RuntimePlatform.WebGLPlayer)
            return $"{hostServerIP}/CDN/WebGL/{appVersion}/{OriginalPackage}";
        else
            return $"{hostServerIP}/CDN/PC/{appVersion}/{OriginalPackage}";
#endif
    }

    /// <summary>
    /// 远端资源地址查询服务类
    /// </summary>
    public class RemoteServices : IRemoteServices
    {
        private readonly string _defaultHostServer;
        private readonly string _fallbackHostServer;

        public RemoteServices(string defaultHostServer, string fallbackHostServer)
        {
            _defaultHostServer = defaultHostServer;
            _fallbackHostServer = fallbackHostServer;
        }
        string IRemoteServices.GetRemoteMainURL(string fileName)
        {
            return $"{_defaultHostServer}/{fileName}";
        }
        string IRemoteServices.GetRemoteFallbackURL(string fileName)
        {
            return $"{_fallbackHostServer}/{fileName}";
        }
    }

}
