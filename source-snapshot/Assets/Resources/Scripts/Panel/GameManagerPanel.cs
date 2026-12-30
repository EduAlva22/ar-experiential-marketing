using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerPanel : MonoBehaviour
{
    public event Action OnMenu;
    public event Action OnItemsMenu;
    public event Action ARPosition;

    public static GameManagerPanel _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        MainMenu();
    }

    public void MainMenu()
    {
        OnMenu?.Invoke();
    }

    public void ItemsMenu()
    {
        OnItemsMenu?.Invoke();
    }
    public void ARposition()
    {
        ARPosition?.Invoke();
    }

    public void CloseAPP()
    {
        Application.Quit();
    }
}
