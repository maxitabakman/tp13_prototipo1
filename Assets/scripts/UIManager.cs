using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
   public GameObject goCartel;
    void Start()
    {
       goCartel=GameObject.FindGameObjectWithTag("Cartel");
      hideCartel();
    }

    // Update is called once per frame
    public void ShowCartel(){
          goCartel.SetActive(true);
    }
     public void hideCartel(){
          goCartel.SetActive(false);
    }
}
