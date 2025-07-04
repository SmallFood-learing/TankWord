using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LanguageSetting : MonoBehaviour
{
    private static LanguageSetting languageSetting;

    /// <summary>
    /// ”Ô—‘œµÕ≥µ•¿˝
    /// </summary>
    public static LanguageSetting Intance { get { return languageSetting; } }

    /// <summary>
    /// ”Ô—‘◊÷µ‰
    /// </summary>
    public Dictionary<string, string> dic_language = new Dictionary<string, string>();

    string tag_texUI = "Ui_Text";
    public enum LanguageKind
    {
        Chinese,
        English,
        Japanese
    }


    public LanguageKind selectedLanguage;

    public Dictionary<string, string> dic_whatLanguage = new Dictionary<string, string>();

    private void Awake()
    {
        if (languageSetting == null) 
        {
            languageSetting = this;
        }
        dic_whatLanguage= RecordPackageVersion.LoadJson<string,string>("sjlsf");
        dic_language = RecordPackageVersion.LoadJson<string, string>(dic_language[selectedLanguage.ToString()]);
    }


    public void PlayerChangeLanguage() 
    {
       
        var GetAllMono = Resources.FindObjectsOfTypeAll<Text>();
        int allMonoCount = GetAllMono.Length;
        for (int i = 0; i < allMonoCount; i++)
        {
            if (GetAllMono[i].tag == tag_texUI&&!(GetAllMono[i].hideFlags == HideFlags.NotEditable ||
              GetAllMono[i].hideFlags == HideFlags.HideAndDontSave)) 
            {
                GetAllMono[i].transform.GetComponent<TextInitialize>().ChangeLanguage();
            }
        }
    }
}
