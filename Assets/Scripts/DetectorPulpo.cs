
using UnityEngine;

public class DetectorPulpo : MonoBehaviour
{
    private ControlPulpo pulpo;

    private void Awake()
    {
        pulpo = GetComponentInParent<ControlPulpo>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pulpo.DetectarJugador();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pulpo.PerderJugador();
        }
    }
}
