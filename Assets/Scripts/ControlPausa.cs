using UnityEngine;

public class ControlPausa : MonoBehaviour
{
    public GameObject panelPausa;
    public MovimientoVigilante movimientoVigilante;

    private bool pausado = false;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            pausado = !pausado;
            panelPausa.SetActive(pausado);
            movimientoVigilante.enabled = !pausado;
            Time.timeScale = pausado ? 0f : 1f;
        }
    }
}