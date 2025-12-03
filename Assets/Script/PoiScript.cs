using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoiScript : MonoBehaviour
{
    public InformationPrefab openPanel;
    public List<InformationPrefab> panels;
    void Start()
    {
        Initiate();       
    }

    public void Initiate()
    {
        foreach (InformationPrefab panel in panels)
        {
            if (panel != null)
            {
                panel.ClosePanel();
            }
        }
    }

    public void CloseOtherPanel()
    {
        foreach (InformationPrefab panel in panels)
        {
            if (panel != openPanel && panel.isOpen)
            {
                panel.ClosePanel();
            }
        }
    }
}
