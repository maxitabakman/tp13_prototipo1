using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class interactive_area : MonoBehaviour
{
    UIManager UIManagerScript;
    // Start is called before the first frame update
    void Start()
    {
        UIManagerScript=GameObject.FindObjectOfType<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter (Collider other){
        Interactable Interactable_script= other.GetComponent<Interactable>();
        if (Interactable_script != null){
            UIManagerScript.ShowCartel();
        }
    }
    void OnTriggerExit(Collider other){
        UIManagerScript.hideCartel();
    }
}
