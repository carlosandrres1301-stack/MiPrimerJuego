using UnityEngine;
using System.Collections.Generic;

public class MovimientoVigilante : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 7f;

    public AudioClip sonidoPaso;                  // NUEVO: sonido de la pisada
    public AudioClip sonidoSalto;                 // NUEVO: sonido del salto
    public float intervaloPasos = 0.35f;          // NUEVO: segundos entre una pisada y otra
    public float volumenPasos = 0.5f;             // NUEVO: volumen de las pisadas (de 0 a 1)

    private Rigidbody2D rb;
    private Animator animador;
    private SpriteRenderer render;
    private AudioSource fuenteAudio;              // NUEVO: el "parlante" del vigilante
    private float temporizadorPasos = 0f;         // NUEVO: cuenta el tiempo entre pisadas
    private HashSet<Collider2D> sueloTocado = new HashSet<Collider2D>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
        render = GetComponent<SpriteRenderer>();
        fuenteAudio = GetComponent<AudioSource>();   // NUEVO: busca el parlante en este objeto
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontal * velocidad, rb.linearVelocity.y);

        animador.SetFloat("velocidad", Mathf.Abs(horizontal));

        if (horizontal > 0.01f)
        {
            render.flipX = false;
        }
        else if (horizontal < -0.01f)
        {
            render.flipX = true;
        }

        // NUEVO: pasos, solo si camina y está tocando el suelo
        if (Mathf.Abs(horizontal) > 0.1f && sueloTocado.Count > 0)
        {
            temporizadorPasos -= Time.deltaTime;
            if (temporizadorPasos <= 0f)
            {
                if (fuenteAudio != null && sonidoPaso != null)
                {
                    fuenteAudio.PlayOneShot(sonidoPaso, volumenPasos);
                }
                temporizadorPasos = intervaloPasos;
            }
        }
        else
        {
            temporizadorPasos = 0f;   // al quedarse quieto o en el aire, la próxima pisada suena de inmediato
        }

        if (Input.GetKeyDown(KeyCode.Space) && sueloTocado.Count > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            if (fuenteAudio != null && sonidoSalto != null)   // NUEVO: suena el salto
            {
                fuenteAudio.PlayOneShot(sonidoSalto);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        foreach (ContactPoint2D punto in collision.contacts)
        {
            if (punto.normal.y > 0.5f)
            {
                sueloTocado.Add(collision.collider);
                break;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        sueloTocado.Remove(collision.collider);
    }
}