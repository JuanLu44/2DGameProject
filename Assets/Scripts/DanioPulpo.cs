
using UnityEngine;

public class DanioPulpo : MonoBehaviour
{
    private bool yaHaDaniado;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (yaHaDaniado || !collision.CompareTag("Player"))
            return;

        if (collision.TryGetComponent(out MovimientoJugador jugador))
        {
            yaHaDaniado = true;
            jugador.QuitarVidas(3);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            yaHaDaniado = false;
        }
    }
}

