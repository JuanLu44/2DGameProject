using UnityEngine;

public class LlaveColeccionable : MonoBehaviour
{
    [Header("Flotación")]
    [SerializeField] private float amplitud = 0.15f;
    [SerializeField] private float velocidadFlotacion = 2f;

    private Vector3 posicionInicial;
    private bool recogida;

    private void Awake()
    {
        posicionInicial = transform.position;
    }

    private void Update()
    {
        float desplazamiento =
            Mathf.Sin(Time.time * velocidadFlotacion) * amplitud;

        transform.position = posicionInicial + Vector3.up * desplazamiento;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (recogida || !collision.CompareTag("Player"))
            return;

        if (collision.TryGetComponent(out MovimientoJugador jugador))
        {
            recogida = true;
            jugador.RecogerLlave();
            Destroy(gameObject);
        }
    }
}