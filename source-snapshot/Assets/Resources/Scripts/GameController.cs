using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;


public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject _potPrefab;
    [SerializeField] private Camera _camera;
    [SerializeField] private TMP_Text _initReloj;
    [SerializeField] private TMP_Text _reloj;
    [SerializeField] private TMP_Text _score;
    [SerializeField] private TMP_Text _scoreFinal;
    //[SerializeField] private GameObject _panel;
    //[SerializeField] private GameObject _panelInit;
    [SerializeField] private float _radioMinimo ;
    [SerializeField] private float _radioMaximo;
    [SerializeField] private float _factorDistancia;
    [SerializeField] private float _gameDuration;
    [SerializeField] private float _timeScan;
    [SerializeField] private int _objectsCount;

    //private float timeRemaining;
    private int _scoreValue = 15;
    private int _scoreEnd;
    private bool start = false;
    private OnInit _initEvent;
    //private EventBus<OnInit> _inicio;
    // Start is called before the first frame update

    private void OnEnable()
    {
        EventBus.Subscribe<OnInit>(Inicio);
        EventBus.Subscribe<OnGame>(GameStarted);
        EventBus.Subscribe<GameOver>(GameFinished);
        EventBus.Subscribe<ScoreAdd>(ScoreIncrease);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<OnInit>(Inicio);
        EventBus.Unsubscribe<OnGame>(GameStarted);
        EventBus.Unsubscribe<GameOver>(GameFinished);
        EventBus.Unsubscribe<ScoreAdd>(ScoreIncrease);
    }
    void Start()
    {
        _initEvent = new OnInit();
        _initEvent.timeToStart = _timeScan;

        EventBus.Publish(_initEvent);

        _scoreEnd = 0;
        //Debug.Log("Inicio el juego");
    }

    // Update is called once per frame
    void Update()
    {
        if ( start && transform.childCount < _objectsCount)
        {
            spawnPot();
        }
    }

    private void Inicio(OnInit init)
    {
        OnTimer cronometro = new OnTimer();
        cronometro.timeToEnd = init.timeToStart;
        cronometro._reloj = _initReloj;
        cronometro.isGame = true;

        EventBus.Publish(cronometro);
    }
    private void GameStarted(OnGame game)
    {
        OnTimer gameCronometro = new OnTimer();
        gameCronometro.timeToEnd = _gameDuration;
        gameCronometro._reloj = _reloj;
        gameCronometro.isGame = false;

        start = true;
        _scoreEnd = 0;

        EventBus.Publish(gameCronometro);
        //inicia el juego
    }
    private void GameFinished(GameOver over)
    {
        start = false;
        _scoreFinal.text = _scoreEnd.ToString();
        foreach (Transform hijo in transform)
        {
            // Destruimos el hijo actual
            Destroy(hijo.gameObject);
        }
    }
    private void ScoreIncrease(ScoreAdd add)
    {
        _scoreEnd += _scoreValue;
        _score.text = _scoreEnd.ToString();
    }
    public void spawnPot()
    {
        float radio = Random.Range(_radioMinimo, _radioMaximo);
        float angulo = Random.Range(0, 360);
        float altura = Random.Range(-0.5f, 1.5f);

        Vector3 posicion = new Vector3(Mathf.Cos(angulo) * radio, 0, Mathf.Sin(angulo) * radio) + _camera.transform.position;
        //posicion.y = 0;
        posicion.y += altura;
        //bool distanciaAceptable = VerificarDistanciaAceptable(posicion);
        bool vistaAceptable = VerificarRango(posicion);

        // Si la distancia no es aceptable, encuentra una nueva posición.
        while (!vistaAceptable)
        {
            radio = Random.Range(_radioMinimo, _radioMaximo);
            angulo = Random.Range(0, 360);
            //altura = Random.Range(-0.5f, 0.5f);
            posicion = new Vector3(Mathf.Cos(angulo) * radio, 0, Mathf.Sin(angulo) * radio) + _camera.transform.position;
            posicion.y = 0;

            vistaAceptable = VerificarRango(posicion);
        }

        //Debug.Log(angulo);
        GameObject objetoInstanciado = Instantiate(_potPrefab, posicion, Quaternion.identity);
        objetoInstanciado.transform.LookAt(_camera.transform);
        objetoInstanciado.transform.rotation = Quaternion.AngleAxis(objetoInstanciado.transform.eulerAngles.y, Vector3.up);
        //Vector3 rotation = new Vector3(0, 90, 0);
        objetoInstanciado.transform.Rotate(new Vector3(0, 90, 0));
        objetoInstanciado.transform.SetParent(transform);
    }

    private bool VerificarRango(Vector3 posicion)
    {
        // Obtiene los planos de la frustum de la cámara.
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(_camera);

        bool distanciaAceptable = VerificarDistanciaAceptable(posicion);

        if (!distanciaAceptable)
        {
            return false;
        }
        else
        {
            // Verifica si la posición está dentro de la frustum de la cámara.
            return GeometryUtility.TestPlanesAABB(frustumPlanes, new Bounds(posicion, Vector3.one));
        }
    }

    private bool VerificarDistanciaAceptable(Vector3 nuevaPosicion)
    {
        GameObject[] objetosGenerados = GameObject.FindGameObjectsWithTag("Pot"); // Asigna un tag a los objetos generados.

        foreach (GameObject objeto in objetosGenerados)
        {
            if (Vector3.Distance(nuevaPosicion, objeto.transform.position) < _factorDistancia)
            {
                return false; // La distancia no es aceptable, los objetos están muy juntos.
            }
        }
        return true; // La distancia es aceptable.
    }

    public void ResetGame()
    {
        OnGame gameStarted;
        EventBus.Publish(gameStarted);
    }
}
