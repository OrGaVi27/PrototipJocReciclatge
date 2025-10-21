using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FallingObjectManager : MonoBehaviour
{
    [Header("Configuración de objetos")]
    public GameObject[] objetos;

    [Header("Puntos de aparición (spawns)")]
    public Transform[] puntosSpawn;

    [Header("Basuras (contenedores)")]
    public GameObject[] basuras; //ORDEN: Plastico, Papel, Organico, Vidrio

    [Header("Interfaz de usuario")]
    public TMP_Text puntuacionTexto;

    private int puntuacion = 0;
    private int ronda = 1;
    private float tiempoEntreSpawns = 2f;

    private int indiceBasuraCorrecta;

    void Awake()
    {
        if (puntosSpawn == null || puntosSpawn.Length == 0)
            Debug.LogWarning("a");

        if (objetos == null || objetos.Length == 0)
            Debug.LogWarning("b");

        if (puntuacionTexto == null)
            Debug.LogWarning("c");

        if (basuras == null || basuras.Length != 4)
            Debug.LogWarning("d");
    }

    void Start()
    {
        indiceBasuraCorrecta = Random.Range(0, basuras.Length);
        Debug.Log("Basura correcta de la partida: " + basuras[indiceBasuraCorrecta].name);

        for (int i = 0; i < basuras.Length; i++)
        {
            if (i == indiceBasuraCorrecta)
                basuras[i].SetActive(true);
            else
                basuras[i].SetActive(false);
        }

        InvokeRepeating(nameof(SpawnObjeto), 1f, tiempoEntreSpawns);
        ActualizarTextoPuntuacion();
    }

    void SpawnObjeto()
    {
        if (objetos.Length == 0 || puntosSpawn.Length == 0) return;

        int tipo = Random.Range(0, objetos.Length);
        int punto = Random.Range(0, puntosSpawn.Length);

        GameObject obj = Instantiate(objetos[tipo], puntosSpawn[punto].position, Quaternion.identity);
        obj.GetComponent<FallingObject>().Configurar(this, ronda);

        Debug.Log("Objeto generado: " + obj.name);
    }

    public void CambiarPuntuacion(int cantidad)
    {
        puntuacion += cantidad;

        if (puntuacion < 0)
            puntuacion = 0;

        ActualizarTextoPuntuacion();
    }
    private void ActualizarTextoPuntuacion()
    {
        if (puntuacionTexto != null)
            puntuacionTexto.text = "Puntos: " + puntuacion;
    }

    public GameObject GetContenedorCorrecto()
    {
        return basuras[indiceBasuraCorrecta];
    }
}
