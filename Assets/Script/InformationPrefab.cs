using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InformationPrefab : MonoBehaviour
{
    public TMP_Text title;
    public Image image;
    public TMP_Text description;
    public AudioSource audio;
    public string titleSet;
    public Sprite imageSet;
    [TextAreaAttribute]
    public string descSet;
    public AudioClip audioSet;
    public bool isOpen = false;
    public GameObject infoButton;
    public GameObject infoPanel;
    public PoiScript poiScript;
    
    void Awake()
    {
        title.text = titleSet;
        image.sprite = imageSet;
        description.text = descSet;
        audio.clip = audioSet;
        isOpen = false;
    }

    void Start()
    {
        ClosePanel();
    }

    public void OpenPanel()
    {
        isOpen = true;
        poiScript.openPanel = this;
        infoButton.SetActive(false);
        infoPanel.SetActive(true);
        poiScript.CloseOtherPanel();
    }
    
    public void ClosePanel()
    {
        isOpen = false;
        infoButton.SetActive(true);
        infoPanel.SetActive(false);
    }
}
