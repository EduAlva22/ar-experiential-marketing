using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class Cronometro : MonoBehaviour
{
    private TMP_Text _reloj = null;
    //private float _tiempoInicial;  // Duración del cronómetro en segundos
    private float _tiempoRestante;
    private bool _isGame;

    private void OnEnable()
    {
        EventBus.Subscribe<OnTimer>(StartClock);
    }


    private void OnDisable()
    {
        EventBus.Unsubscribe<OnTimer>(StartClock);
    }
    void Start()
    {
        //tiempoRestante = tiempoInicial;
        //_reloj.text = tiempoInicial.ToString("f0");
    }

    void Update()
    {
        if(_reloj != null && _tiempoRestante >= 0)
        {
            // Resta el tiempo transcurrido desde el último frame
            _tiempoRestante -= Time.deltaTime;

            _reloj.text = _tiempoRestante.ToString("f0");

            // Verifica si el tiempo ha llegado a cero
            if (_tiempoRestante <= 0f)
            {
                _tiempoRestante = 0f;  // Asegura que el tiempo no sea negativo
                _reloj = null;
                if (_isGame)
                {
                    OnGame gameStarted;
                    EventBus.Publish(gameStarted);
                }
                else
                {
                    GameOver gameFinished;
                    EventBus.Publish(gameFinished);
                }
                //Debug.Log("¡Tiempo agotado!");
                // Aquí puedes agregar cualquier acción que desees cuando el tiempo se agote
            }
        }

    }

    private void StartClock(OnTimer timer)
    {
        //Debug.Log("Inicio el Juego");
        _reloj = timer._reloj;
        _tiempoRestante = timer.timeToEnd;
        _isGame = timer.isGame;
    }
}
