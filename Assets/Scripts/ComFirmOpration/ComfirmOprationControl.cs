using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ComfirmOprationControl : MonoBehaviour
{
    /// <summary>
    /// 确认操作界面Object
    /// </summary>
    public GameObject obj_Opration;

    /// <summary>
    /// 进度条Object
    /// </summary>
    public GameObject obj_PregressBar;

    /// <summary>
    /// 进度条Slider
    /// </summary>
    public Slider sli_PregressBar;

    /// <summary>
    /// 进度条提示
    /// </summary>
    public Text tex_SliderReminder;

    /// <summary>
    /// 进度条百分比提示
    /// </summary>
    public Text tex_ProgressReminder;

    /// <summary>
    /// 文本提示器
    /// </summary>
    public Text tex_Reminder;

    /// <summary>
    /// 确认执行按钮
    /// </summary>
    public Button btn_Sure;

    /// <summary>
    /// 取消执行按钮
    /// </summary>
    public Button btn_Cancel;

    /// <summary>
    /// 初始化操作提示面板
    /// </summary>
    /// <param name="TipNumber"></param>
    /// <param name="SureEvent"></param>
    public void InitializeOprationPanel(string TipNumber,UnityAction SureEvent=null, bool openSlider = false, string sliderTips="") 
    {
        //if (openSlider) 
        {
            RefreshRemindText(TipNumber);
            obj_PregressBar.SetActive(openSlider);
            tex_SliderReminder.text = sliderTips;
            BtnSureAddEvent(SureEvent);
        }
    }



    /// <summary>
    /// 刷新文本提示
    /// </summary>
    /// <param name="TipNumber"></param>
    public void RefreshRemindText(string TipNumber) 
    {
        tex_Reminder.text = LanguageSetting.Intance.dic_language[TipNumber];
    }

    

    /// <summary>
    /// 确定操作按钮添加事件
    /// </summary>
    /// <param name="Addevent"></param>
    public void BtnSureAddEvent(UnityAction Addevent) 
    {
        if (Addevent == null)
        {
            btn_Sure.onClick.AddListener(OprationPanelSwitch);
        }
        else 
        {
            btn_Sure.onClick.AddListener(Addevent);
        }
    }


    /// <summary>
    /// 取消本次操作
    /// </summary>
    public void BtnCancelOpration()
    {
        btn_Sure.onClick.RemoveAllListeners();
        OprationPanelSwitch();
    }


    /// <summary>
    /// 进度条值改变
    /// </summary>
    /// <param name="value"></param>
    public void SliderChange(float value) 
    {
        sli_PregressBar.value = value;
        tex_ProgressReminder.text = (value * 100).ToString() + "%";
    }



    /// <summary>
    /// 操作面板开关
    /// </summary>
    private void OprationPanelSwitch() 
    {
        if (obj_Opration.activeSelf)
        {
            obj_Opration.SetActive(false);
            tex_Reminder.text = "";
        }
        else 
        {
            obj_Opration.SetActive(true);
        }
    }

}
