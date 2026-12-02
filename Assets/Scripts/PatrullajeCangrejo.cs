
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PatrullajeCangrejo : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;

    [Header("Detección")]
    [SerializeField] private Transform detectorPared;
    [SerializeField] private Transform detectorSuelo;
    [SerializeField] private float distanciaDeteccion = 0.5f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    private bool movimientoHaciaDerecha = true;
    private bool puedeGirar = true;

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
        float direccion = movimientoHaciaDerecha ? 1f : -1f;

        bool hayPared = false;
        bool haySuelo = true;

        // Detectar pared.
        if (detectorPared != null)
        {
            Vector3 origenPared = transform.TransformPoint(
                new Vector3(
                    Mathf.Abs(detectorPared.localPosition.x) * direccion,
                    detectorPared.localPosition.y,
                    detectorPared.localPosition.z
                )
            );

            RaycastHit2D pared = Physics2D.Raycast(
                origenPared,
                new Vector2(direccion, 0f),
                distanciaDeteccion,
                capaSuelo
            );

            hayPared = pared.collider != null;
        }

        // Detectar suelo delante.
        if (detectorSuelo != null)
        {
            float posicionX = Mathf.Abs(detectorSuelo.localPosition.x);

            Vector3 origenSuelo = transform.TransformPoint(
                new Vector3(
                    posicionX * direccion,
                    detectorSuelo.localPosition.y,
                    detectorSuelo.localPosition.z
                )
            );

            RaycastHit2D suelo = Physics2D.Raycast(
                origenSuelo,
                Vector2.down,
                distanciaDeteccion,
                capaSuelo
            );

            haySuelo = suelo.collider != null;
        }

        bool obstaculo = hayPared || !haySuelo;

        if (obstaculo && puedeGirar)
        {
            movimientoHaciaDerecha = !movimientoHaciaDerecha;
            puedeGirar = false;
        }
        else if (!obstaculo)
        {
            puedeGirar = true;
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
            Debug.LogError(
                "El objeto Player necesita MovimientoJugador en la raíz"
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        float direccion = movimientoHaciaDerecha ? 1f : -1f;

        if (detectorSuelo != null)
        {
            float posicionX = Mathf.Abs(detectorSuelo.localPosition.x);

            Vector3 origen = transform.TransformPoint(
                new Vector3(
                    posicionX * direccion,
                    detectorSuelo.localPosition.y,
                    detectorSuelo.localPosition.z
                )
            );

            Gizmos.color = Color.green;
            Gizmos.DrawRay(
                origen,
                Vector3.down * distanciaDeteccion
            );
        }

        if (detectorPared != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawRay(
                detectorPared.position,
                Vector3.right * direccion * distanciaDeteccion
            );
        }
    }
}
