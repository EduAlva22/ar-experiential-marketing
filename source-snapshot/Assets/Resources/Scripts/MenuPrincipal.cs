using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    //public List<Button> Buttons;
    //public string scenename;


    void Start()
    {
       // Buttons[0].onClick.AddListener(TaskOnClick_Scene1);
       // Buttons[1].onClick.AddListener(TaskOnClick_Scene2);
       // Buttons[2].onClick.AddListener(TaskOnClick_Exit);
    }

    public void ChangeScene(string scenename)
    {
        SceneManager.LoadScene(scenename);
    }

}
