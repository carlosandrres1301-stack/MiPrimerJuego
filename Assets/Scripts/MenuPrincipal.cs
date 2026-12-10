using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private AudioSource fuenteAudio;
    [SerializeField] private AudioClip sonidoNavegar;
    [SerializeField] private AudioClip sonidoConfirmar;
    [SerializeField] private AudioClip sonidoEspera;
    [SerializeField] private float pausaConfirmacion = 0.3f;
    [SerializeField] private float pausaEspera = 0.5f;

    private bool cargando;

    public void SonidoNavegar()
    {
        if (cargando) return;
        fuenteAudio.PlayOneShot(sonidoNavegar);
    }

    public void Jugar()
    {
        if (cargando) return;
        cargando = true;
        Time.timeScale = 1f;
        StartCoroutine(CargarJuego());
    }

    private IEnumerator CargarJuego()
    {
        fuenteAudio.PlayOneShot(sonidoConfirmar);
        yield return new WaitForSeconds(pausaConfirmacion);
        fuenteAudio.PlayOneShot(sonidoEspera);
        yield return new WaitForSeconds(pausaEspera);
        SceneManager.LoadScene("SampleScene");
    }
}