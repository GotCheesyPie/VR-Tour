using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceMainCamera : MonoBehaviour
{
    private Transform targetTransform;
    private Transform localTrans;
    // Start is called before the first frame update
    void Start()
    {
        localTrans = GetComponent<Transform>();
        targetTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(targetTransform)
        {
            localTrans.LookAt(2*localTrans.position - targetTransform.position);
        }
    }
}
