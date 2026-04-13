using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_PasswordManager : MonoBehaviour
{

    public GameObject txt_ResultadoContra;
    public TextMeshProUGUI txt_ResultadoContraTexto;
    public TMP_InputField input_Password;
    

    // Start is called before the first frame update
    void Start()
    {
        txt_ResultadoContra.SetActive(false);
    }

    public void ValidatePassword()
    {
         txt_ResultadoContra.SetActive(true);
         txt_ResultadoContraTexto.text = input_Password.text;
    }

}
