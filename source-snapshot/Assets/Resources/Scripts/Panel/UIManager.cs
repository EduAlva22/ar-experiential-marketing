using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuCanvas;
    [SerializeField] private GameObject _itemsMenuCanvas;
    [SerializeField] private GameObject _arPositionCanvas;

    private Transform _mainMenuChild;
    private Transform _itemsMenuChild;
    private Transform _itemsMenuChildOne;
    private Transform _arPositionChild;
    private Transform _arPositionChildOne;

    // Start is called before the first frame update
    void Start()
    {
        GameManagerPanel._instance.OnMenu += ActivateMenu;
        GameManagerPanel._instance.ARPosition += ActivateARPosition;
        GameManagerPanel._instance.OnItemsMenu += ActivateItemsMenu;

        _mainMenuChild = _mainMenuCanvas.transform.GetChild(0);
        _itemsMenuChild = _itemsMenuCanvas.transform.GetChild(0);
        _itemsMenuChildOne = _itemsMenuCanvas.transform.GetChild(1);
        _arPositionChild = _arPositionCanvas.transform.GetChild(0);
        _arPositionChildOne = _arPositionCanvas.transform.GetChild(1);

        ActivateMenu();
    }

    private void ActivateItemsMenu()
    {
        _mainMenuChild.DOScale(new Vector3(0, 0, 0), 0.3f);

        _itemsMenuChild.DOScale(new Vector3(1, 1, 1), 0.5f);
        _itemsMenuChildOne.DOScale(new Vector3(1, 1, 1), 0.3f);
        _itemsMenuChildOne.DOMoveY(600, 0.3f);

    }

    private void ActivateMenu()
    {
        _mainMenuChild.DOScale(new Vector3(1f, 1f, 1f), 0.3f);

        _itemsMenuChild.DOScale(new Vector3(0, 0, 0), 0.5f);
        _itemsMenuChildOne.DOScale(new Vector3(0, 0, 0), 0.3f);
        _itemsMenuChildOne.DOMoveY(180, 0.3f);

        _arPositionChild.DOScale(new Vector3(0, 0, 0), 0.3f);
        _arPositionChildOne.DOScale(new Vector3(0, 0, 0), 0.3f);
       
    }

    private void ActivateARPosition()
    {
        _mainMenuChild.DOScale(new Vector3(0, 0, 0), 0.3f);

        _itemsMenuChild.DOScale(new Vector3(0, 0, 0), 0.5f);
        _itemsMenuChildOne.DOScale(new Vector3(0, 0, 0), 0.3f);
        _itemsMenuChildOne.DOMoveY(180, 0.3f);

        _arPositionChild.DOScale(new Vector3(1f, 1f, 1f), 0.3f);
        _arPositionChildOne.DOScale(new Vector3(1f, 1f, 1f), 0.3f);

    }

   

    
}
