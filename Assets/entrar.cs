using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class entrar : MonoBehaviour
{
    public GameObject panelInicio;
    public GameObject panelChatboot;

    public void entrarAula()
    {
        panelInicio.SetActive(false);
        panelChatboot.SetActive(true);
    }

    public void salirAula()
    {
        panelInicio.SetActive(true);
        panelChatboot.SetActive(false);
    }
}
