using UnityEngine;

public class InteraccionCorazon : MonoBehaviour
{
    public float velocidadGiro = 80f;
    private int direccion = 0; // 0 = quieto, 1 = derecha, -1 = izquierda

    void Update()
    {
        // Si la dirección es diferente de 0, rota el objeto de forma continua
        if (direccion != 0)
        {
            transform.Rotate(Vector3.up * direccion * velocidadGiro * Time.deltaTime);
        }
    }

    // Funciones públicas que llamarán los botones
    public void IniciarGiroDerecha() { direccion = 1; }
    public void IniciarGiroIzquierda() { direccion = -1; }
    public void DetenerGiro() { direccion = 0; }
}