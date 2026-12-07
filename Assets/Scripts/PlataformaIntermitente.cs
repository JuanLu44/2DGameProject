using UnityEngine;
using System.Collections;

public class PlataformaIntermitente : MonoBehaviour
{
    [Header("Tiempos")]
    [SerializeField] private float tiempoVisible = 3f;
    [SerializeField] private float tiempoAviso = 1f;
    [SerializeField] private float tiempoOculta = 2f;

    [Header("Aviso visual")]
    [SerializeField] private Color colorAviso = new Color(1f, 0.65f, 0.1f);

    private SpriteRenderer[] sprites;
    private Collider2D[] colisionadores;

    private Color[] coloresOriginales;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();
        colisionadores = GetComponentsInChildren<Collider2D>();

        coloresOriginales = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            coloresOriginales[i] = sprites[i].color;
        }
    }

    private void Start()
    {
        StartCoroutine(CicloPlataforma());
    }

    private IEnumerator CicloPlataforma()
    {
        while (true)
        {
            // Plataforma visible y sólida.
            ActivarColision(true);
            CambiarColorOriginal();

            yield return new WaitForSeconds(tiempoVisible);

            // Aviso naranja antes de desaparecer.
            CambiarColorAviso();

            yield return new WaitForSeconds(tiempoAviso);

            // Desaparece y deja de ser sólida.
            ActivarColision(false);

            foreach (SpriteRenderer sprite in sprites)
            {
                sprite.enabled = false;
            }

            yield return new WaitForSeconds(tiempoOculta);

            // Vuelve a aparecer.
            foreach (SpriteRenderer sprite in sprites)
            {
                sprite.enabled = true;
            }
        }
    }

    private void ActivarColision(bool activar)
    {
        foreach (Collider2D colisionador in colisionadores)
        {
            colisionador.enabled = activar;
        }
    }

    private void CambiarColorAviso()
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.color = colorAviso;
        }
    }

    private void CambiarColorOriginal()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i].color = coloresOriginales[i];
        }
    }
}
