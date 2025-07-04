
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

public class PlayerSetting : MonoBehaviour
{
    public enum _Channel
    {
        OFFICIAL,//官网端
        QUICK,//快克
        DOUYIN,//抖音
    }
    static string[] scenes = new string[] { "Assets/Scenes/TestScene.unity" };//打包的场景

    //// Start is called before the first frame update
    //[MenuItem("Tools/build")]
    //public static void S_tart()
    //{
    //    PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, "DOUYIN");
    //    BuildPipeline.BuildPlayer(scenes, "Douyin.apk", BuildTarget.Android, BuildOptions.None);

    //}

    

    //[MenuItem("Tools/BuildChannelAPK")]
    public static void BuildChannelApk()
    {
        BuildForOfficial(_Channel.QUICK);
        return;
        Texture2D[] tempDefaultIcon;
        Texture2D[] tempLogo;
        string defaultIconPath; //游戏图标只能单个//"Assets/ArtIcon/Coin/2.png"    
        string[] logoPaths ;
        var tempChanel = _Channel.QUICK;

        switch (tempChanel)
        {
            case _Channel.OFFICIAL:
            default:
                defaultIconPath = "Assets/ArtIcon/Coin/2.png";
                logoPaths = new string[] {//"Assets/ArtIcon/Coin/86.png"   //游戏logo可以复数
                    "Assets/ArtIcon/Coin/86.png"
                };
                break;
            case _Channel.QUICK:
                defaultIconPath = "Assets/ArtIcon/Coin/2.png";
                logoPaths = new string[] {//"Assets/ArtIcon/Coin/86.png"   //游戏logo可以复数
                    "Assets/ArtIcon/Coin/39.png"
                };
                break;
            case _Channel.DOUYIN:
                defaultIconPath = "Assets/ArtIcon/Coin/2.png";
                logoPaths = new string[] {//"Assets/ArtIcon/Coin/86.png"   //游戏logo可以复数
                    "Assets/ArtIcon/Coin/14.png"
                };
                break;
        }

        switch (tempChanel)
        {
            case _Channel.OFFICIAL:
            default:
                //游戏图标只能一张
                tempDefaultIcon = new Texture2D[] {
                    AssetDatabase.LoadAssetAtPath<Texture2D>(defaultIconPath)
                     };
                tempLogo = new Texture2D[logoPaths.Length];
                //游戏logo可以复数
                for (int i = 0; i < logoPaths.Length; i++)
                {
                    tempLogo[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(logoPaths[i]);
                }
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, tempDefaultIcon);
                PlayerSettings.companyName = "ailaohuyou";//公司名
                PlayerSettings.bundleVersion = "1.0.0";//版本
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.yourcompany.yourapp.official");//包名
                PlayerSettings.productName = "我的游戏-官网";//产品名
                
                SetLogo(tempLogo);
                BuildForOfficial(tempChanel);
                break;
            case _Channel.QUICK:

                //游戏图标只能一张
                tempDefaultIcon = new Texture2D[] {
                    AssetDatabase.LoadAssetAtPath<Texture2D>(defaultIconPath)
                     };
                tempLogo = new Texture2D[logoPaths.Length];
                //游戏logo可以复数
                for (int i = 0; i < logoPaths.Length; i++)
                {
                    tempLogo[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(logoPaths[i]);
                }
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, tempDefaultIcon);
                PlayerSettings.companyName = "ailaohuyou";//公司名
                PlayerSettings.bundleVersion = "1.0.0";//版本
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.yourcompany.yourapp.quick");//包名
                PlayerSettings.productName = "我的游戏-快克";//产品名

                SetLogo(tempLogo);
                BuildForOfficial(tempChanel);

                break;
            case _Channel.DOUYIN:
                //游戏图标只能一张
                tempDefaultIcon = new Texture2D[] {
                    AssetDatabase.LoadAssetAtPath<Texture2D>(defaultIconPath)
                     };
                tempLogo = new Texture2D[logoPaths.Length];
                //游戏logo可以复数
                for (int i = 0; i < logoPaths.Length; i++)
                {
                    tempLogo[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(logoPaths[i]);
                }
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, tempDefaultIcon);
                PlayerSettings.companyName = "ailaohuyou";//公司名
                PlayerSettings.bundleVersion = "1.0.0";//版本
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.yourcompany.yourapp.douyin");//包名
                PlayerSettings.productName = "我的游戏-抖音";//产品名

                SetLogo(tempLogo);
                BuildForOfficial(tempChanel);

                break;
        }

       
    }


    /// <summary>
    /// 设置游戏loge
    /// </summary>
    /// <param name="tempLogo"></param>
    private static void SetLogo(Texture2D[] tempLogo)
    {
        if (tempLogo != null)
        {
            var tempSplashLogos = new PlayerSettings.SplashScreenLogo[tempLogo.Length];

            for (int i = 0; i < tempLogo.Length; i++)
            {
                // 创建一个 SplashScreenLogo 实例
                tempSplashLogos[i] = new PlayerSettings.SplashScreenLogo
                {
                    logo = TextureToSprite(tempLogo[i]), // 设置 Logo 纹理
                    duration = 2.0f // 设置 Logo 显示时间（秒）
                };
            }

            PlayerSettings.SplashScreen.logos = tempSplashLogos;// new PlayerSettings.SplashScreenLogo[] { tempSplashLogos };
            PlayerSettings.SplashScreen.backgroundColor = Color.black;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
        }
    }


    /// <summary>
    /// 将texture2d转换为sprite
    /// </summary>
    /// <param name="texture"></param>
    /// <returns></returns>
    private static Sprite TextureToSprite(Texture2D texture) 
    {
        if (texture != null) 
        {
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        }
        return null;
    }



    /// <summary>
    /// 构建渠道包
    /// </summary>
    /// <param name="_Channel"></param>
    public static void BuildForOfficial(_Channel _Channel)
    {
        // 获取当前宏定义
        string currentDefines = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android);

        CheckChannel(_Channel, ref currentDefines);
        // 设置新的宏定义
        PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, currentDefines);

        // 构建 APK
        BuildPipeline.BuildPlayer(scenes, _Channel.ToString().ToLower()+".apk", BuildTarget.Android, BuildOptions.None);
    }


    /// <summary>
    /// 检查并替换为新的宏定义
    /// </summary>
    /// <param name="nowChannel"></param>
    /// <param name="currentDefines"></param>
    private static void CheckChannel(_Channel nowChannel,ref string currentDefines)
    {
        string[] tempMacroDefinition = currentDefines.Split(";");
        currentDefines = "";
        for (int i = 0; i < tempMacroDefinition.Length; i++)
        {
            foreach (_Channel item in Enum.GetValues(typeof(_Channel)))
            {
                if (item.ToString() == tempMacroDefinition[i]&& tempMacroDefinition[i]!=nowChannel.ToString()) 
                {
                    tempMacroDefinition[i] = nowChannel.ToString();
                }
            }
            currentDefines += tempMacroDefinition[i]+";";
        }

    }

}
#endif
