using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class PlayerLives : MonoBehaviour
{
    public static PlayerLives Instance;

    [Header("SONIDO DE DAÑO")]
    [SerializeField] private AudioSource sonidoDano;

    [Header("VIDAS")]
    [SerializeField] private int vidasMaximas = 3;
    private int vidasActuales;

    [Header("INTERFAZ")]
    [SerializeField] private TMP_Text textoVidas;
    [SerializeField] private GameObject pantallaMoriste;

    private bool juegoTerminado = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        vidasActuales = vidasMaximas;

        pantallaMoriste.SetActive(false);

        ActualizarVidas();
    }

    public void PerderVida()
    {
        if (juegoTerminado) return;

        vidasActuales--;

        // Reproducir sonido al perder una vida
        if (sonidoDano != null)
        {
            sonidoDano.PlayOneShot(sonidoDano.clip);
        }

        ActualizarVidas();

        Debug.Log("Vidas restantes: " + vidasActuales);

        if (vidasActuales <= 0)
        {
            Morir();
        }
    }

    void ActualizarVidas()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "VIDAS: " + vidasActuales;
        }
    }

    void Morir()
    {
        juegoTerminado = true;

        // Cambiar a la música de Game Over
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOverMusic();
        }

        pantallaMoriste.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME OVER");
    }

    public void ReiniciarEscena()
    {
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReiniciarMusicaJuego();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}