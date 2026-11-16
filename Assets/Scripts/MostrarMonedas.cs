using UnityEngine;
using UnityEngine.UI;

public class MostrarMonedas : MonoBehaviour
{
    void Start()
    {
        // Muestra las monedas que quedaron guardadas al ganar
        GetComponent<Text>().text = "Monedas: " + ControlJuego.monedasFinales;
    }
}