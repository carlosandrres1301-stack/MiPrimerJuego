using UnityEngine;

public class GeneradorLadron : MonoBehaviour
{
    public GameObject prefabLadron;
    public Transform[] puntos;
    public float tiempoEntreApariciones = 10f;
    public int tamanoReserva = 2;

    private GameObject[] reserva;
    private float temporizador = 0f;

    void Awake()
    {
        reserva = new GameObject[tamanoReserva];
        for (int i = 0; i < tamanoReserva; i++)
        {
            reserva[i] = Instantiate(prefabLadron);
            reserva[i].SetActive(false);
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
    }

    void Generar()
    {
        for (int i = 0; i < reserva.Length; i++)
        {
            if (!reserva[i].activeSelf)
            {
                int punto = Random.Range(0, puntos.Length);
                reserva[i].transform.position = puntos[punto].position;
                reserva[i].SetActive(true);
                return;
            }
        }
    }
}