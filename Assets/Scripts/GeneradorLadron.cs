using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GeneradorLadron : MonoBehaviour
{
    public GameObject prefabLadron;
    public Transform[] puntos;
    public Light2D[] luces;
    public AudioClip sonidoLadron;
    public float tiempoEntreApariciones = 10f;
    public int tamanoReserva = 2;
    public float intensidadReposo = 0.3f;
    public float intensidadAlerta = 2.5f;

    private GameObject[] reserva;
    private int[] puntoDeCadaLadron;
    private float temporizador = 0f;

    void Awake()
    {
        reserva = new GameObject[tamanoReserva];
        puntoDeCadaLadron = new int[tamanoReserva];
        for (int i = 0; i < tamanoReserva; i++)
        {
            reserva[i] = Instantiate(prefabLadron);
            reserva[i].SetActive(false);
            puntoDeCadaLadron[i] = -1;
        }
    }

    void Update()
    {
        temporizador += Time.deltaTime;
        if (temporizador >= tiempoEntreApariciones)
        {
            temporizador = 0f;
            Generar();
        }
        ActualizarLuces();
    }

    void Generar()
    {
        for (int i = 0; i < reserva.Length; i++)
        {
            if (!reserva[i].activeSelf)
            {
                int punto = Random.Range(0, puntos.Length);
                reserva[i].transform.position = puntos[punto].position;
                puntoDeCadaLadron[i] = punto;
                reserva[i].SetActive(true);
                AudioSource fuente = reserva[i].GetComponent<AudioSource>();
                if (fuente != null && sonidoLadron != null)
                {
                    fuente.clip = sonidoLadron;
                    fuente.loop = true;
                    fuente.Play();
                }
                return;
            }
        }
    }

    void ActualizarLuces()
    {
        if (luces == null) return;
        for (int j = 0; j < luces.Length; j++)
        {
            if (luces[j] == null) continue;
            bool atacada = false;
            for (int i = 0; i < reserva.Length; i++)
            {
                if (reserva[i].activeSelf && puntoDeCadaLadron[i] == j)
                {
                    atacada = true;
                }
            }
            if (atacada)
            {
                luces[j].intensity = intensidadAlerta + Mathf.Sin(Time.time * 8f) * 0.5f;
            }
            else
            {
                luces[j].intensity = intensidadReposo;
            }
        }
    }
}