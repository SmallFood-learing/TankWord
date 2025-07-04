using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextInitialize : MonoBehaviour
{
    Text tex_show;

    private void Awake()
    {
        tex_show = transform.GetComponent<Text>();
        Debug.Log("------------");
        //ChangeLanguage();
    }

    /// <summary>
    /// –ﬁ∏ƒœ‘ æ”Ô—‘
    /// </summary>
    public void ChangeLanguage() 
    {
        tex_show.text = LanguageSetting.Intance.dic_language[transform.name];
    }
}
