using UnityEngine;

public class Trampolin : MonoBehaviour
{
    [Header("Impulso")]
    [SerializeField] private float fuerzaImpulso = 12f;

    [Header("Animación")]
    [SerializeField] private Animator animador;

    private bool ocupado;

    private void Awake()
    {
        if (animador == null)
            animador = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ocupado || !collision.CompareTag("Player"))
            return;

        Rigidbody2D jugador = collision.attachedRigidbody;

        if (jugador == null)
            return;

        // Solo se activa cuando el jugador está cayendo.
        if (jugador.linearVelocity.y > 0.1f)
            return;

        ocupado = true;

        // Detenemos la caída y aplicamos el impulso.
        jugador.linearVelocity = new Vector2(
            jugador.linearVelocity.x,
            0f
        );

        jugador.AddForce(
            Vector2.up * fuerzaImpulso,
            ForceMode2D.Impulse
        );

        // Activamos la animación.
        if (animador != null)
            animador.SetTrigger("Activar");
    }

    // Se llama al terminar la animación.
    public void ReiniciarTrampolin()
    {
        ocupado = false;
    }
}

