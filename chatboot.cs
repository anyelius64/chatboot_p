using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class chatboot : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text pregunta;
    public TMP_Text respuesta;

    private Dictionary<string, string> respuestasClave;

    void Start()
    {
        pregunta.text = "";
        respuesta.text = "";
        inputField.text = "";
        inputField.ActivateInputField();

        respuestasClave = new Dictionary<string, string>
        {
            { "nombre", "Me llamo Anyelo." },
            { "edad", "tengo 23 años." },
            { "ayuda", "no estoy seguro." },
            { "bien", "si, pero un poco raro"},
            { "ok", "Perfecto. !gracias¡"},
            { "bueno", "Eso suena positivo"},
            { "mal", "si un poco"},
            { "triste", "a veces por la soledad"},
        };
    }

    public void EnviarRespuesta()
    {
        string usuario_pregunta = inputField.text;

        if (string.IsNullOrEmpty(usuario_pregunta))
        return;

        pregunta.text = usuario_pregunta;

        //busca palabra clave
        foreach (var i in respuestasClave)
        {
            if (usuario_pregunta.Contains(i.Key))
            {
                respuesta.text = i.Value;
                inputField.text = "";
                inputField.ActivateInputField();
                return;
            }
        }

        //si no encontro ninguna palabra clave
        respuesta.text = "interesante, cuentame mas";
        inputField.text = "";
        inputField.ActivateInputField();
    }

    /*
    // Update is called once per frame
    void Update()
    {
        
    }*/
}
