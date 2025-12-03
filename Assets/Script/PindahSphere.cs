using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PindahSphere : MonoBehaviour
{
    public List<GameObject> spheres;
    public int curIndex = 0;
    
    void Start()
    {
        foreach (GameObject cur in spheres)
        {
            if (cur != null)
            {
                cur.SetActive(false);
            }
        }
        spheres[0].SetActive(true);
    }
    
    public void ChangeSphereToIndex(int index)
    {
        spheres[curIndex].SetActive(false);
        curIndex = index;
        spheres[index].SetActive(true);
        spheres[index].GetComponent<PoiScript>().Initiate();
    }
}
