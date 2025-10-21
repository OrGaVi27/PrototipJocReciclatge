using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [Header("Tipo intrínseco del objeto")]
    public string tipoBasura; //ORDEN: Plastico, Papel, Organico, Vidrio

    private FallingObjectManager gameManager;
    private float velocidad = 2f;

    private int PuntosGanar = 5;
    private int PuntosPerder = -3;

    public void Configurar(FallingObjectManager gm, int ronda)
    {
        gameManager = gm;
        velocidad = 2f + (ronda * 0.5f);
    }

    void Update()
    {
        transform.Translate(Vector2.down * velocidad * Time.deltaTime);

        if (transform.position.y < -20f)
            Destroy(gameObject);
    }

    private void OnMouseDown()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameManager == null)
        {
            Debug.LogWarning("GameManager es null!");
            return;
        }

        GameObject contenedorCorrecto = gameManager.GetContenedorCorrecto();

        if (tipoBasura == contenedorCorrecto.tag)
        {
            gameManager.CambiarPuntuacion(PuntosGanar);
            Debug.Log(PuntosGanar);
        }
        else
        {
            gameManager.CambiarPuntuacion(PuntosPerder);
            Debug.Log(PuntosPerder);
        }

        Destroy(gameObject);
    }
}
