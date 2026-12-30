using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemButtonManager : MonoBehaviour
{
    //[SerializeField] private GameObject _item3DModel;
    private string _itemName;
    private string _itemDescription;
    private Sprite _itemImage;
    private GameObject _item3DModel;

    public string ItemName {  set { _itemName = value; } }
    public string ItemDescription {  set { _itemDescription = value; } }
    public Sprite ItemImage { set { _itemImage = value; } }
    public GameObject Item3DModel { set {  _item3DModel = value; } }

    private ARInterectationManager _interectationManager;

    // Start is called before the first frame update
    void Start()
    {
        transform.GetChild(0).GetComponent<TMP_Text>().text = _itemName;
        transform.GetChild(1).GetComponent<RawImage>().texture = _itemImage.texture;
        transform.GetChild(2).GetComponent<TMP_Text>().text = _itemDescription;

        var button = GetComponent<Button>();
        button.onClick.AddListener(GameManagerPanel._instance.ARposition);
        button.onClick.AddListener(Create3DModel);

        _interectationManager = FindObjectOfType<ARInterectationManager>();
    }

    private void Create3DModel()
    {
        _interectationManager.Item3DModel = Instantiate(_item3DModel);
    }

}
