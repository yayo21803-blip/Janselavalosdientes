using UnityEngine;

public class BreathingEffect : MonoBehaviour
{
    [Header("Breathing Settings")]
    [SerializeField] private float breathingSpeed = 1f;
    [SerializeField] private float breathingAmount = 0.05f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float scale = 1f + Mathf.Sin(Time.time * breathingSpeed) * breathingAmount;

        transform.localScale = originalScale * scale;
    }
}
