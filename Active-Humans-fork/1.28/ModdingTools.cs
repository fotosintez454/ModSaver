using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ModdingTools : MonoBehaviour {

    bool NotAdded = true;
    Sprite s;

    private float orthoOrg; 
    private float orthoCurr;
    private Vector3 scaleOrg;
    private Vector3 posOrg;

    private void Start(){
        DontDestroyOnLoad(this.gameObject);
        DontDestroyOnLoad(this);



        orthoOrg = Camera.main.orthographicSize;
        orthoCurr = orthoOrg;
        scaleOrg = transform.localScale;
        posOrg = Camera.main.WorldToViewportPoint(new Vector3(0.95f, 0.95f, Camera.main.nearClipPlane));

        GetComponent<Renderer>().material.renderQueue = 4000;

    }

    private void LateUpdate() {
        float osize = Camera.main.orthographicSize;
        if(orthoCurr != osize || transform.position != Camera.main.ViewportToWorldPoint(posOrg)) {
            transform.localScale = scaleOrg * osize / orthoOrg;
            orthoCurr = osize;
            transform.position = Camera.main.ViewportToWorldPoint(posOrg);
        }


    }

    private void Update(){
        if(Input.GetKeyUp(KeyCode.DownArrow)) {
            Debug.Log("aaaa");
            ModEntryBehaviour[] myItems = FindObjectsOfType(typeof(ModEntryBehaviour)) as ModEntryBehaviour[];
            Debug.Log("Found " + myItems.Length + " instances with this script attached");
            foreach(ModEntryBehaviour item in myItems) {
                Debug.Log(item.gameObject.name);
                item.ForceReload();
            }
        }
    }
}
