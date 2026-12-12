using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControlPulpo : MonoBehaviour
{
    private enum Estado
    {
        Oculto,
        Subiendo,
        Persiguiendo,
        Regresando,
        Escondiendose
    }

    [Header("Movimiento")]
    [SerializeField] private float velocidadSubida = 4f;
    [SerializeField] private float velocidadPersecucion = 3f;
    [SerializeField] private float velocidadRegreso = 4f;

    [Header("Referencias")]
    [SerializeField] private Transform puntoSuperficie;

    [Header("Persecución")]
    [SerializeField] private float distanciaPersecucion = 12f;

    private Rigidbody2D fisica;
    private SpriteRenderer sprite;
    private Animator animador;

    private Vector2 posicionInicial;
    private Vector2 posicionSuperficie;

    private Estado estado = Estado.Oculto;
    private bool yaHaDañado;
    private bool jugadorDetectado;

    [SerializeField] private float tiempoAntesDeHacerDano = 0.7f;

    private float momentoEnQuePuedeDañar;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        animador = GetComponent<Animator>();

        posicionInicial = fisica.position;

        fisica.bodyType = RigidbodyType2D.Kinematic;
        fisica.gravityScale = 0f;
        fisica.constraints = RigidbodyConstraints2D.FreezeRotation;

        sprite.enabled = false;
        animador.enabled = false;
    }

    private void FixedUpdate()
    {
        switch (estado)
        {
            case Estado.Subiendo:
                Subir();
                break;

            case Estado.Persiguiendo:
                Perseguir();
                break;

            case Estado.Regresando:
                Regresar();
                break;

            case Estado.Escondiendose:
                Esconderse();
                break;
        }
    }

    public void DetectarJugador()
    {
        jugadorDetectado = true;

        if (estado == Estado.Persiguiendo)
            return;

        if (estado == Estado.Oculto)
        {
            posicionSuperficie = new Vector2(
                posicionInicial.x,
                puntoSuperficie.position.y
            );

            sprite.enabled = true;
            animador.enabled = true;
        }

        yaHaDañado = false;
        OrientarSprite(true);
        estado = Estado.Subiendo;
    }

    public void PerderJugador()
    {
        jugadorDetectado = false;

        if (estado == Estado.Persiguiendo || estado == Estado.Subiendo)
        {
            estado = Estado.Regresando;
        }
    }

    private void Subir()
    {
        MoverHacia(posicionSuperficie, velocidadSubida);

        if (Vector2.Distance(fisica.position, posicionSuperficie) < 0.05f)
        {
            fisica.position = posicionSuperficie;
            momentoEnQuePuedeDañar = Time.time + tiempoAntesDeHacerDano;
            estado = Estado.Persiguiendo;
        }
    }

    private void Perseguir()
    {
        if (!jugadorDetectado)
        {
            estado = Estado.Regresando;
            return;
        }

        OrientarSprite(true);

        Vector2 destino = new Vector2(
            posicionSuperficie.x + distanciaPersecucion,
            posicionSuperficie.y
        );

        MoverHacia(destino, velocidadPersecucion);

        if (fisica.position.x >= destino.x - 0.05f)
            estado = Estado.Regresando;

        OrientarSprite(true);
    }

    private void Regresar()
    {
        if (jugadorDetectado)
        {
            OrientarSprite(true);
            estado = Estado.Persiguiendo;
            return;
        }

        OrientarSprite(false);

        Vector2 destino = posicionSuperficie;

        MoverHacia(destino, velocidadRegreso);

        if (Vector2.Distance(fisica.position, destino) < 0.05f)
        {
            fisica.position = destino;
            estado = Estado.Escondiendose;
        }

        OrientarSprite(false);
    }

    private void Esconderse()
    {
        Vector2 destino = posicionInicial;

        MoverHacia(destino, velocidadSubida);

        if (Vector2.Distance(fisica.position, destino) < 0.05f)
        {
            fisica.position = destino;

            sprite.enabled = false;
            animador.enabled = false;

            estado = Estado.Oculto;
        }
    }

    private void MoverHacia(Vector2 destino, float velocidad)
    {
        Vector2 nuevaPosicion = Vector2.MoveTowards(
            fisica.position,
            destino,
            velocidad * Time.fixedDeltaTime
        );

        fisica.MovePosition(nuevaPosicion);
    }

    

    private void OrientarSprite(bool mirandoDerecha)
    {
        if (sprite != null)
            sprite.flipX = mirandoDerecha;
    }
}