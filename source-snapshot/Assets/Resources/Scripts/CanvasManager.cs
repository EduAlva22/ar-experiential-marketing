using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup _scanCanvas;
    [SerializeField] private CanvasGroup _gameCanvas;
    [SerializeField] private CanvasGroup _finalCanvas;

    private void OnEnable()
    {
        EventBus.Subscribe<OnInit>(Initialization);
        EventBus.Subscribe<OnGame>(OnGame);
        EventBus.Subscribe<GameOver>(GameOver);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnInit>(Initialization);
        EventBus.Unsubscribe<OnGame>(OnGame);
        EventBus.Unsubscribe<GameOver>(GameOver);
    }

    // Start is called before the first frame update
    void Start()
    {
        //Initialization();
    }

    private void Initialization(OnInit init)
    {
        Debug.Log("Se mando a llamar el evento");
        _scanCanvas.Toggle(true);
        _gameCanvas.Toggle(false);
        _finalCanvas.Toggle(false); 
        //Invoke("OnGame", init.timeToStart);
    }

    private void OnGame(OnGame game)
    {
        _scanCanvas.Toggle(false);
        _gameCanvas.Toggle(true);
        _finalCanvas.Toggle(false);
    }

    private void GameOver(GameOver gameover)
    {
        _scanCanvas.Toggle(false);
        _gameCanvas.Toggle(false);
        _finalCanvas.Toggle(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
