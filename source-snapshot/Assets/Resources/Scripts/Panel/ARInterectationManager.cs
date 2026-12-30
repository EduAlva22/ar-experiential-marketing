using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARInterectationManager : MonoBehaviour
{
    [SerializeField] private Camera _aRCamera;
    private ARRaycastManager _aRraycastManager;
    private List<ARRaycastHit> _hits = new List<ARRaycastHit>();

    private GameObject _aRPointer;
    private GameObject _item3DModel;
    private GameObject _itemSelected;

    private bool _isInitialPosition;
    private bool _isOverUI;
    private bool _isOver3DModel;

    private Vector2 _initialTouchPosition;

    public GameObject Item3DModel
    {
        set
        {
            _item3DModel = value;
            _item3DModel.transform.position = _aRPointer.transform.position;
            _item3DModel.transform.parent = _aRPointer.transform;
            _isInitialPosition = true;

        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _aRPointer = transform.GetChild(0).gameObject;
        _aRraycastManager = FindObjectOfType<ARRaycastManager>();
        GameManagerPanel._instance.OnMenu += SetItemPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isInitialPosition)
        {
            Vector2 middlePointScreen = new Vector2(Screen.width / 2, Screen.height / 2);
            _aRraycastManager.Raycast(middlePointScreen, _hits, TrackableType.Planes);
            if (_hits.Count > 0)
            {
                transform.position = _hits[0].pose.position;
                transform.rotation = _hits[0].pose.rotation;
                _aRPointer.SetActive(true);
                _isInitialPosition = false;
            }
        }

        if( Input.touchCount > 0 )
        {
            Touch touchOne = Input.GetTouch(0);
            if (touchOne.phase == TouchPhase.Began)
            {
                var touchPosition = touchOne.position;
                _isOverUI = isTapOverUI(touchPosition);
                _isOver3DModel = isTapOver3DModel(touchPosition);
            }

            if(touchOne.phase == TouchPhase.Moved)
            {
                if (_aRraycastManager.Raycast(touchOne.position, _hits, TrackableType.Planes))
                {
                    Pose hitPose = _hits[0].pose;
                    if (!_isOverUI && _isOver3DModel)
                    {
                        transform.position = hitPose.position;
                    }
                }
            }

            if ( Input.touchCount == 2 )
            {
                Touch touchTwo = Input.GetTouch(1);
                if(touchOne.phase == TouchPhase.Began ||  touchTwo.phase == TouchPhase.Began)
                {
                    _initialTouchPosition = touchTwo.position - touchOne.position;
                }

                if(touchOne.phase == TouchPhase.Moved ||  touchTwo.phase == TouchPhase.Moved)
                {
                    Vector2 currentTouchPos = touchTwo.position - touchOne.position;
                    float angle = Vector2.SignedAngle(_initialTouchPosition, currentTouchPos);
                    _item3DModel.transform.rotation = Quaternion.Euler(0, _item3DModel.transform.eulerAngles.y - angle, 0);
                    _initialTouchPosition = currentTouchPos;
                }
            }

            if (_isOver3DModel && _item3DModel == null && !_isOverUI)
            {
                GameManagerPanel._instance.ARposition();
                _item3DModel = _itemSelected;
                _itemSelected = null;
                _aRPointer.SetActive(true);
                transform.position = _item3DModel.transform.position;
                _item3DModel.transform.parent = _aRPointer.transform;
            }
        }
    }

    private bool isTapOver3DModel(Vector2 touchPosition)
    {
        Ray ray = _aRCamera.ScreenPointToRay(touchPosition);
        if(Physics.Raycast(ray, out RaycastHit hit3DModel))
        {
            if (hit3DModel.collider.CompareTag("Item"))
            {
                _itemSelected = hit3DModel.transform.gameObject;
                return true;
            }
        }

        return false;
    }

    private bool isTapOverUI(Vector2 touchPosition)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = new Vector2(touchPosition.x, touchPosition.y);

        List<RaycastResult> result = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, result);

        return result.Count > 0;
    }

    private void SetItemPosition()
    {
        if (_item3DModel != null)
        {
            _item3DModel.transform.parent = null;
            _aRPointer?.SetActive(false);
            _item3DModel = null;
        }
    }

    public void DeleteItem()
    {
        Destroy(_item3DModel);
        _aRPointer.SetActive(false);
        GameManagerPanel._instance.MainMenu();
    }
}
