using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDestroy : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private float distanciaRaycast = 20f;
    [SerializeField] private Transform puntoDisparo;

    [Header("Efecto del rayo")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private ParticleSystem burbujas;
    [SerializeField] private float duracionRayo = 0.5f;

    [Header("Sonido de burbujas")]
    [SerializeField] private AudioSource sonidoBurbujas;

    [Header("Configuración de Entrada")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction disparar;
    private float tiempoRestante = 0f;

    void Awake()
    {
        burbujas.Stop();
        sonidoBurbujas.Stop();
        sonidoBurbujas.loop = true;

        disparar = inputActions.FindActionMap("Player").FindAction("Attack");
    }

    void OnEnable()
    {
        disparar.Enable();
    }

    void OnDisable()
    {
        disparar.Disable();
        burbujas.Stop();
        sonidoBurbujas.Stop();
    }

    void OnDestroy()
    {
        disparar.Dispose();
    }

    void Update()
    {
        if (disparar.WasPressedThisFrame())
        {
            burbujas.transform.position = puntoDisparo.position;
            burbujas.transform.rotation = puntoDisparo.rotation;

            burbujas.Play();
        }

        // Mantener las burbujas activas mientras se dispara
        if (disparar.IsPressed())
        {
            burbujas.transform.position = puntoDisparo.position;
            burbujas.transform.rotation = puntoDisparo.rotation;

            if (!burbujas.isPlaying)
                burbujas.Play();

            // Sonido continuo
            if (!sonidoBurbujas.isPlaying)
                sonidoBurbujas.Play();

            DispararRaycast();
        }
        else
        {
            // Detener burbujas y sonido al soltar
            if (burbujas.isPlaying)
                burbujas.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );

            if (sonidoBurbujas.isPlaying)
                sonidoBurbujas.Stop();
        }

        // Mantener visible el rayo durante un tiempo
        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    void DispararRaycast()
    {
        Ray rayo = new Ray(
            puntoDisparo.position,
            puntoDisparo.forward
        );

        Vector3 puntoFinal = puntoDisparo.position +
                             puntoDisparo.forward * distanciaRaycast;

        if (Physics.Raycast(rayo, out RaycastHit hit, distanciaRaycast))
        {
            puntoFinal = hit.point;

            Debug.Log("Impacto: " + hit.collider.gameObject.name);

            Destroy(hit.collider.gameObject);
        }

        // Dibujar el rayo
        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, puntoDisparo.position);
        lineRenderer.SetPosition(1, puntoFinal);

        tiempoRestante = duracionRayo;
    }
}