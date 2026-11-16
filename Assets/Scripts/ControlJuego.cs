using UnityEngine;  
using UnityEngine.SceneManagement;  // Para cambiar de escena (Ganaste/Perdiste)
using UnityEngine.UI;               // Para los textos de la interfaz
public class ControlJuego : MonoBehaviour
{
    public static ControlJuego instancia;   // Acceso global desde otros scripts
    public static int monedasFinales;   // Monedas guardadas para la pantalla Ganaste
    public int vidas = 3;
    public int monedas = 0;
    public float duracionTurno = 120f;      // 2 minutos en segundos

    public Text textoVidas;     // Aquí arrastraremos los textos de pantalla
    public Text textoMonedas;
    public Text textoTiempo;

    public AudioClip sonidoMoneda;          // El archivo de sonido de la moneda
    public AudioClip sonidoAlarma;          // El archivo de sonido al perder una vida
    private AudioSource fuenteAudio;        // El "parlante" que reproduce los sonidos

    private float tiempoRestante;
    private int ultimoSegundo = -1;         // NUEVO: el último segundo que se escribió en pantalla
    private bool juegoTerminado = false;

    void Awake()
    {
        instancia = this;               // Guarda la única copia del controlador
        tiempoRestante = duracionTurno;
        fuenteAudio = GetComponent<AudioSource>();   // Busca el parlante en este objeto
    }

    void Update()
    {
        if (juegoTerminado) return;     // Si ya terminó, no hacer nada más

        tiempoRestante -= Time.deltaTime;   // Cuenta regresiva segundo a segundo

        int segundos = Mathf.Max(0, Mathf.CeilToInt(tiempoRestante));   // NUEVO: se calcula una sola vez por cuadro

        if (segundos != ultimoSegundo)  // NUEVO: solo si el segundo cambió
        {
            ultimoSegundo = segundos;   // NUEVO: se recuerda el segundo que se muestra
            if (textoTiempo != null)    // Si hay texto conectado, lo actualiza
            {
                textoTiempo.text = "Tiempo: " + segundos;
            }
        }

        if (tiempoRestante <= 0f) Ganar();  // ¡Sobreviviste los 2 minutos!
    }

    public void AgregarMoneda()         // Lo llama el script del ladrón
    {
        monedas++;
        if (textoMonedas != null) textoMonedas.text = "Monedas: " + monedas;
        if (fuenteAudio != null && sonidoMoneda != null) fuenteAudio.PlayOneShot(sonidoMoneda);   // Suena la moneda
    }

    public void PerderVida()            // Lo llama el script del ladrón
    {
        vidas--;
        if (textoVidas != null) textoVidas.text = "Vidas: " + vidas;
        if (vidas > 0 && fuenteAudio != null && sonidoAlarma != null) fuenteAudio.PlayOneShot(sonidoAlarma);   // Suena la alarma
        if (vidas <= 0) Perder();
    }

    void Ganar()
    {
        juegoTerminado = true;
        monedas += 5;                   // Bono de terminar el turno
        monedasFinales = monedas;       // Se guarda con el bono incluido
        SceneManager.LoadScene("Ganaste");
    }

    void Perder()
    {
        juegoTerminado = true;
        SceneManager.LoadScene("Perdiste");
    }
}