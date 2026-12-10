using UnityEngine;

public class ControlPuerta : MonoBehaviour
{
    [Header("Colisionadores")]
    [SerializeField] private Collider2D colliderSolido;

    private Animator animator;
    private bool abierta = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (abierta || !collision.CompareTag("Player"))
            return;

        if (collision.TryGetComponent(out MovimientoJugador jugador))
        {
            if (jugador.TieneLlave)
            {
                abierta = true;
                animator.SetTrigger("Abrir");
                colliderSolido.enabled = false;
            }
        }
    }
}