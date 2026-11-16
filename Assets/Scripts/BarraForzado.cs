using UnityEngine;

public class BarraForzado : MonoBehaviour
{
    public float tiempoLlenado = 8f;
    public Transform barra;

    private float progreso = 0f;
    private bool vigilanteCerca = false;
    private bool terminado = false;

    void OnEnable()
    {
        progreso = 0f;
        terminado = false;
        vigilanteCerca = false;
        barra.localScale = new Vector3(0f, barra.localScale.y, 1f);
        barra.localPosition = new Vector3(-1f, barra.localPosition.y, 0f);
    }

    void Update()
    {
        if (terminado) return;
        if (Time.timeScale == 0f) return;

        progreso += Time.deltaTime / tiempoLlenado;
        float ancho = progreso * 2f;
        barra.localScale = new Vector3(ancho, barra.localScale.y, 1f);
        barra.localPosition = new Vector3(-(2f - ancho) / 2f, barra.localPosition.y, 0f);

        if (vigilanteCerca && Input.GetKeyDown(KeyCode.E))
        {
            terminado = true;
            ControlJuego.instancia.AgregarMoneda();
            gameObject.SetActive(false);
            return;
        }
        if (progreso >= 1f)
        {
            terminado = true;
            ControlJuego.instancia.PerderVida();
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.GetComponent<MovimientoVigilante>() != null) vigilanteCerca = true;
    }

    void OnTriggerExit2D(Collider2D otro)
    {
        if (otro.GetComponent<MovimientoVigilante>() != null) vigilanteCerca = false;
    }
}