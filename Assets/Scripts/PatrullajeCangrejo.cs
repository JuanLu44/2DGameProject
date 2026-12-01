using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PatrullakeCangrejo : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;

    [Header("Detección")]
    [SerializeField] private Transform detectorPared;
    [SerializeField] private Transform detectorSuelo;
    [SerializeField] private float distanciaDeteccion = 0.15f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    private bool movimientoHaciaDerecha = true;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponentInChildren<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        ComprobarObstaculos();

        float direccion = movimientoHaciaDerecha ? 1f : -1f;

        fisica.linearVelocity = new Vector2(
            direccion * velocidad,
            fisica.linearVelocity.y
        );

        OrientarSprite();
    }

    private void ComprobarObstaculos()
    {
        Vector2 direccion = movimientoHaciaDerecha
            ? Vector2.right
            : Vector2.left;

        bool detectarPared = false;
        bool detectarBorde = false;

        // Comprobar pared si tiene detector asignado.
        if (detectorPared != null)
        {
            RaycastHit2D pared = Physics2D.Raycast(
                detectorPared.position,
                direccion,
                distanciaDeteccion,
                capaSuelo
            );

            detectarPared = pared.collider != null;
        }

        // Comprobar borde si tiene detector asignado.
        if (detectorSuelo != null)
        {
            RaycastHit2D suelo = Physics2D.Raycast(
                detectorSuelo.position,
                Vector2.down,
                distanciaDeteccion,
                capaSuelo
            );

            detectarBorde = suelo.collider == null;
        }

        if (detectarPared || detectarBorde)
        {
            movimientoHaciaDerecha = !movimientoHaciaDerecha;
        }
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;

        renderizador.flipX = movimientoHaciaDerecha;
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player"))
            return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.QuitarVida();
        }
        else
        {
            Debug.LogError("El objeto Player necesita MovimientoJugador en la raíz");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectorPared != null)
        {
            Gizmos.color = Color.red;
            Vector3 direccion = movimientoHaciaDerecha
                ? Vector3.right
                : Vector3.left;

            Gizmos.DrawRay(
                detectorPared.position,
                direccion * distanciaDeteccion
            );
        }

        if (detectorSuelo != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawRay(
                detectorSuelo.position,
                Vector3.down * distanciaDeteccion
            );
        }
    }
}
