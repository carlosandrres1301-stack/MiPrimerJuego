using UnityEngine;

public class SeguirCamara : MonoBehaviour
{
    public Transform objetivo;   // A quien sigue (el vigilante)

    void Update()
    {
        // La camara copia la posicion X del vigilante
        // (solo X: no sube ni baja con los saltos)
        Vector3 nuevaPos = transform.position;
        nuevaPos.x = objetivo.position.x;
        transform.position = nuevaPos;
    }
}