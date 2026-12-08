using UnityEngine;

public class SeguirCamara : MonoBehaviour
{
    [SerializeField] private Transform objetivo;              // el vigilante
    [SerializeField] private float tiempoSuavizado = 0.15f;   // segundos
    [SerializeField] private float mitadNivel = 15f;          // el suelo va de -15 a 15

    private float desplazamiento;     // distancia cámara-vigilante al empezar
    private float velocidadCamara;    // la usa SmoothDamp
    private Camera camara;
    private SpriteRenderer dibujo;

    void Start()
    {
        camara = GetComponent<Camera>();
        dibujo = objetivo.GetComponent<SpriteRenderer>();
        desplazamiento = transform.position.x - objetivo.position.x;
    }

    // Corre después de que el vigilante ya se movió
    void LateUpdate()
    {
        if (Time.deltaTime == 0f) return;   // en pausa la cámara no se toca

        float medioAncho = camara.orthographicSize * camara.aspect;

        // Mirar un poco hacia donde camina (regla de los tercios)
        float lado = dibujo.flipX ? -1f : 1f;
        float adelanto = lado * medioAncho / 3f;

        float deseada = objetivo.position.x + desplazamiento + adelanto;

        // Tope para no mostrar más allá del suelo
        float limite = Mathf.Max(0f, mitadNivel - medioAncho);
        deseada = Mathf.Clamp(deseada, -limite, limite);

        Vector3 posicion = transform.position;
        posicion.x = Mathf.SmoothDamp(posicion.x, deseada, ref velocidadCamara, tiempoSuavizado);
        transform.position = posicion;
    }
}