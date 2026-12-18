using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System;

public class GameManager : MonoBehaviour
{
    public static event Action EmpezarJuego;
    public static event Action<bool> CambioPausa;

    public GameObject miCanvas;

    [Header("Configuración de Entrada")]
    public InputActionAsset inputActions;
    private InputAction pauseAction;
    private InputActionMap gameplayMap;   // ← NUEVO

    private bool estaPausado = false;

    [SerializeField] private float tiempoAntesDeEmpezar = 3f;

    [Header("Referencias del juego")]
    [SerializeField] private RaycastDestroy scriptPistola;

    private InputActionMap uiMap;

    void Awake()
    {
        pauseAction = inputActions.FindActionMap("UI").FindAction("Pause");

        gameplayMap = inputActions.FindActionMap("Player");

        uiMap = inputActions.FindActionMap("UI");
    }

    void OnEnable()
    {
        pauseAction.Enable();
        pauseAction.performed += OnPausePressed;
    }

    void OnDisable()
    {
        pauseAction.performed -= OnPausePressed;
        pauseAction.Disable();
    }

    void Start()
    {
        if (miCanvas != null)
            miCanvas.SetActive(false);

        Time.timeScale = 1f;

        StartCoroutine(IniciarJuegoConRetraso());
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (estaPausado)
            Reanudar();
        else
            Pausar();
    }

    public void Pausar()
    {
        miCanvas.SetActive(true);
        Time.timeScale = 0f;
        estaPausado = true;

        if (scriptPistola != null)
            scriptPistola.enabled = false;

        if (gameplayMap != null)
            gameplayMap.Disable();

        if (uiMap != null)
            uiMap.Enable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reanudar()
    {
        miCanvas.SetActive(false);
        Time.timeScale = 1f;
        estaPausado = false;

        if (scriptPistola != null)
        scriptPistola.enabled = true;
        if (gameplayMap != null)
            gameplayMap.Enable();

        CambioPausa?.Invoke(false);
    }

    public void Menu(string Menú)
    {
        Time.timeScale = 1f;
        // Por seguridad, reactiva gameplay al salir de la escena
        if (gameplayMap != null) gameplayMap.Enable();
        SceneManager.LoadScene(0);
    }

    public void Salir()
    {
        Application.Quit();
    }

    IEnumerator IniciarJuegoConRetraso()
    {
        yield return new WaitForSeconds(tiempoAntesDeEmpezar);
        EmpezarJuego?.Invoke();
    }
}