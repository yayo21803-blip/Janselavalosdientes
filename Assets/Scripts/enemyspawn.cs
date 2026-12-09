using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class enemyspawn : MonoBehaviour

{
    [Header("INTERFAZ DE RONDAS")]
    //[SerializeField] private float retrasoEnemigos = 1f;
    [SerializeField] private GameObject roundImage;
    [SerializeField] private TMPro.TextMeshProUGUI roundText;

    [Header("RONDAS")]
    [SerializeField] private int enemigosIniciales = 10;
    [SerializeField] private int enemigosExtraPorRonda = 5;

    [SerializeField] private float reduccionTiempoPorRonda = 0.2f;
    [SerializeField] private float tiempoMinimoLimite = 0.5f;

    private int rondaActual = 0;
    [Header("ENEMIGOS DEL TECHO")]
    [SerializeField] private GameObject[] spawnPointsTecho;
    [SerializeField] private GameObject[] enemyPrefabsTecho;

    [Header("ENEMIGOS DEL SUELO")]
    [SerializeField] private GameObject[] spawnPointsSuelo;
    [SerializeField] private GameObject[] enemyPrefabsSuelo;

    [Header("CONFIGURACIÓN")]
    [SerializeField] private int limiteEnemigos = 10;
    [SerializeField] private float tiempoMinimo = 1f;
    [SerializeField] private float tiempoMaximo = 4f;

    private int enemigosSpawneados = 0;

    private int ultimoIndiceTecho = -1;
    private int ultimoIndiceSuelo = -1;

    private Coroutine rutinaSpawn;
    private float tiempoMinimoOriginal;
    private float tiempoMaximoOriginal;

    void Awake()
    {
        GameManager.EmpezarJuego += EmpezarRonda;
        tiempoMinimoOriginal = tiempoMinimo;
        tiempoMaximoOriginal = tiempoMaximo;
    }

    void OnDestroy()
    {
        GameManager.EmpezarJuego -= EmpezarRonda;
    }

    void EmpezarRonda()
    {
        if (rutinaSpawn != null)
        {
            StopCoroutine(rutinaSpawn);
        }

        rondaActual++;
        Debug.Log("ROUND " + rondaActual + " ACTIVADO");

        roundImage.SetActive(true);
        roundText.text = "ROUND " + rondaActual;

        StartCoroutine(OcultarRoundImage());

        enemigosSpawneados = 0;

        ultimoIndiceTecho = -1;
        ultimoIndiceSuelo = -1;

        limiteEnemigos = enemigosIniciales +
                         (rondaActual - 1) * enemigosExtraPorRonda;

        float reduccion = (rondaActual - 1) * reduccionTiempoPorRonda;

        tiempoMinimo = Mathf.Max(
            tiempoMinimoOriginal - reduccion,
            tiempoMinimoLimite
        );

        tiempoMaximo = Mathf.Max(
            tiempoMaximoOriginal - reduccion,
            tiempoMinimo
        );



        Debug.Log("¡RONDA " + rondaActual + "! Enemigos: " + limiteEnemigos);

        StartCoroutine(IniciarSpawnConRetraso());
    }
    IEnumerator IniciarSpawnConRetraso()
    {
        yield return new WaitForSeconds(4f);

        rutinaSpawn = StartCoroutine(RutinaSpawn());
    }
    IEnumerator OcultarRoundImage()
    {
        yield return new WaitForSeconds(3f);
        roundImage.SetActive(false);
    }
    IEnumerator RutinaSpawn()
    {
        while (enemigosSpawneados < limiteEnemigos)
        {
            float espera = Random.Range(tiempoMinimo, tiempoMaximo);
            yield return new WaitForSeconds(espera);

            SpawnEnemy();
        }

        Debug.Log("Se alcanzó el límite de enemigos.");
        rutinaSpawn = null;
    }

    int ElegirSP(GameObject[] puntos, ref int ultimoIndice)
    {
        if (puntos.Length <= 1) return 0;

        int nuevoIndice;

        do
        {
            nuevoIndice = Random.Range(0, puntos.Length);
        } while (nuevoIndice == ultimoIndice);

        ultimoIndice = nuevoIndice;

        return nuevoIndice;
    }

    void SpawnEnemy()
    {
        bool hayTecho = spawnPointsTecho.Length > 0 &&
                        enemyPrefabsTecho.Length > 0;

        bool haySuelo = spawnPointsSuelo.Length > 0 &&
                        enemyPrefabsSuelo.Length > 0;

        if (!hayTecho && !haySuelo)
        {
            Debug.LogWarning("No hay enemigos o Spawn Points asignados.");
            return;
        }

        // Elegir categoría de enemigo
        bool usarTecho;

        if (hayTecho && haySuelo)
        {
            usarTecho = Random.value < 0.5f;
        }
        else
        {
            usarTecho = hayTecho;
        }

        GameObject enemigoSeleccionado;
        Transform puntoSeleccionado;

        if (usarTecho)
        {
            int indiceEnemigo = Random.Range(0, enemyPrefabsTecho.Length);

            enemigoSeleccionado = enemyPrefabsTecho[indiceEnemigo];

            int indiceSP = ElegirSP(
                spawnPointsTecho,
                ref ultimoIndiceTecho
            );

            puntoSeleccionado = spawnPointsTecho[indiceSP].transform;
        }
        else
        {
            int indiceEnemigo = Random.Range(0, enemyPrefabsSuelo.Length);

            enemigoSeleccionado = enemyPrefabsSuelo[indiceEnemigo];

            int indiceSP = ElegirSP(
                spawnPointsSuelo,
                ref ultimoIndiceSuelo
            );

            puntoSeleccionado = spawnPointsSuelo[indiceSP].transform;
        }

        Instantiate(
            enemigoSeleccionado,
            puntoSeleccionado.position,
            puntoSeleccionado.rotation
        );

        enemigosSpawneados++;

        Debug.Log(
            "Enemigos generados: " +
            enemigosSpawneados + "/" + limiteEnemigos
        );
    }
}