using UnityEngine;
using System.Collections.Generic;

public class MovimientoVigilante : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float fuerzaSalto = 7f;

    [SerializeField] private AudioClip sonidoPaso;
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField] private float intervaloPasos = 0.35f;
    [SerializeField] private float volumenPasos = 0.5f;

    private Rigidbody2D rb;
    private Animator animador;
    private SpriteRenderer render;
    private AudioSource fuenteAudio;
    private float temporizadorPasos = 0f;
    private float horizontal = 0f;          // lo que el jugador pide con las flechas
    private bool saltoPendiente = false;    // se oprimió Espacio y falta saltar
    private HashSet<Collider2D> sueloTocado = new HashSet<Collider2D>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
        render = GetComponent<SpriteRenderer>();
        fuenteAudio = GetComponent<AudioSource>();
    }

    // Cada fotograma: leer las teclas, animar y sonar
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && sueloTocado.Count > 0)
        {
            saltoPendiente = true;
        }

        animador.SetFloat("velocidad", Mathf.Abs(horizontal));

        if (horizontal > 0.01f)
        {
            render.flipX = false;
        }
        else if (horizontal < -0.01f)
        {
            render.flipX = true;
        }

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
            temporizadorPasos = 0f;
        }
    }

    // Cada paso de física (50 por segundo): mover y saltar
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * velocidad, rb.linearVelocity.y);

        if (saltoPendiente)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            saltoPendiente = false;
            if (fuenteAudio != null && sonidoSalto != null)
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