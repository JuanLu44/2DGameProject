using UnityEngine;

public class LlaveColeccionable : MonoBehaviour
{
    [Header("Flotación")]
    [SerializeField] private float amplitud = 0.15f;
    [SerializeField] private float velocidadFlotacion = 2f;

    [Header("Brillo")]
    [SerializeField] private SpriteRenderer spriteBrillo;
    [SerializeField] private float brilloMinimo = 0.15f;
    [SerializeField] private float brilloMaximo = 0.65f;
    [SerializeField] private float velocidadBrillo = 2f;

    private Vector3 posicionInicial;
    private bool recogida;

    private void Awake()
    {
        posicionInicial = transform.position;

        if (spriteBrillo == null)
            Debug.LogError("Asigna el SpriteRenderer del objeto Brillo.", this);
    }

    private void Update()
    {
        // Flotación de la llave.
        float desplazamiento =
            Mathf.Sin(Time.time * velocidadFlotacion) * amplitud;

        transform.position = posicionInicial + Vector3.up * desplazamiento;

        // Pulso de intensidad del halo.
        if (spriteBrillo != null)
        {
            float intensidad =
                (Mathf.Sin(Time.time * velocidadBrillo) + 1f) / 2f;

            Color color = spriteBrillo.color;
            color.a = Mathf.Lerp(brilloMinimo, brilloMaximo, intensidad);

            spriteBrillo.color = color;
        }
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