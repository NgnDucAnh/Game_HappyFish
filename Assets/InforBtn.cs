using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InforBtn : MonoBehaviour
{
    public GameObject InforPanel;
    public void ShowInfor(){
        InforPanel.SetActive(true);
    }
    public void HideInfor(){
        InforPanel.SetActive(false);
        
    }
}
