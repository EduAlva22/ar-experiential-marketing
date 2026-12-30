using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public static bool GameisPaused = false;
    public Animator ControladorPausa;

    //private float timeRemaining;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MenuPausa()
    {
        if (GameisPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    void Resume()
    {
        GameisPaused = false;
        ControladorPausa.SetTrigger("In");
    }

    void Pause()
    {
        GameisPaused = true;
        ControladorPausa.SetTrigger("Out");
    }
}
