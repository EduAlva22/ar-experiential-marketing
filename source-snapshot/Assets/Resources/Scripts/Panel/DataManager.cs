using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    [SerializeField] private List<Item> _items = new List<Item>();
    [SerializeField] private GameObject _buttonContainer;
    [SerializeField] private ItemButtonManager _itemButtonManager;

    // Start is called before the first frame update
    void Start()
    {
        GameManagerPanel._instance.OnItemsMenu += CreateButtons;
    }

    private void CreateButtons()
    {
        foreach (var item in _items)
        {
            ItemButtonManager itemButton;
            itemButton = Instantiate(_itemButtonManager, _buttonContainer.transform);
            itemButton.ItemName = item.ItemName;
            itemButton.ItemDescription = item.ItemDescription;
            itemButton.ItemImage = item.ItemImage;
            itemButton.Item3DModel = item.Item3DModel;
            itemButton.name = item.ItemName;
        }

        GameManagerPanel._instance.OnItemsMenu -= CreateButtons;
    }

}
