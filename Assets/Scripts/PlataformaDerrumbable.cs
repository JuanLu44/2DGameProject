using UnityEngine;
using System.Collections;

public class PlataformaDerrumbable : MonoBehaviour
{
    [Header("Tiempos")]
    [SerializeField] private float tiempoAviso = 0.5f;
    [SerializeField] private float tiempoOculta = 3f;

    [Header("Efectos")]
    [SerializeField] private Color colorAviso = new Color(1f, 0.5f, 0.2f);
    [SerializeField] private float intensidadTemblor = 0.05f;

    private SpriteRenderer sprite;
    private Collider2D colisionador;
    private Color colorOriginal;
    private Vector3 posicionOriginal;
    private bool activada;
    private bool temblando;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        colisionador = GetComponent<Collider2D>();

        colorOriginal = sprite.color;
        posicionOriginal = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (activada || !collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D jugadorFisica = collision.rigidbody;

        bool vieneDesdeArriba =
            collision.transform.position.y > transform.position.y;

        bool estaCayendo =
            jugadorFisica != null && jugadorFisica.linearVelocity.y <= 0.05f;

        if (vieneDesdeArriba && estaCayendo)
        {
            activada = true;
            StartCoroutine(CicloDerrumbe());
        }
    }

    private IEnumerator CicloDerrumbe()
    {
        sprite.color = colorAviso;

        temblando = true;
        yield return new WaitForSeconds(tiempoAviso);
        temblando = false;

        transform.position = posicionOriginal;
        sprite.color = colorOriginal;

        sprite.enabled = false;
        colisionador.enabled = false;

        yield return new WaitForSeconds(tiempoOculta);

        transform.position = posicionOriginal;
        sprite.enabled = true;
        colisionador.enabled = true;

        activada = false;
    }

    private void Update()
    {
        if (temblando)
        {
            float x = Random.Range(-intensidadTemblor, intensidadTemblor);
            transform.position = posicionOriginal + new Vector3(x, 0f, 0f);
        }
    }
}
