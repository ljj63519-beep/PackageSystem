using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GamePanel: MonoBehaviour
{
    public Button Close_Button;
    public Button Start_Button;
    public GameObject Canvas;
    // Start is called before the first frame update
    void Start()
    {
        Canvas.SetActive(false);
        Close_Button.onClick.AddListener(ButtonClose);
        Start_Button.onClick.AddListener(ButtonOpen);
    }
    public void ButtonClose()
    {
        Canvas.SetActive(false);
    }
    public void ButtonOpen()
    {
        Canvas.SetActive(true);
    }
}
