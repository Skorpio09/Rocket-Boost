using UnityEngine;
using System.Collections;
public class TimedVisibility : MonoBehaviour
{
[Header("Fade Settings")]
    public float fadeInDuration = 1f;
    public float visibleDuration = 2f;
    public float fadeOutDuration = 1f;
    public float hiddenDuration = 3f; // NEW: how long it stays off
    public bool loop = true;

    private Material mat;
    private Color baseColor;
    private Color baseEmission;
    private MeshRenderer meshRenderer;
    private Collider sphereCollider;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        sphereCollider = GetComponent<Collider>();
        mat = meshRenderer.material;

        mat.EnableKeyword("_EMISSION");

        baseColor = mat.color;
        baseEmission = mat.GetColor("_EmissionColor");

        // Start invisible
        mat.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
        mat.SetColor("_EmissionColor", baseEmission * 0f);
        meshRenderer.enabled = false;
        sphereCollider.enabled = false;

        StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        while (true)
        {
            // --- Fade In ---
            meshRenderer.enabled = true;
            yield return StartCoroutine(FadeMaterial(0f, 1f, fadeInDuration));
            sphereCollider.enabled = true;

            // --- Stay visible ---
            yield return new WaitForSeconds(visibleDuration);

            // --- Fade Out ---
            sphereCollider.enabled = false;
            yield return StartCoroutine(FadeMaterial(1f, 0f, fadeOutDuration));
            meshRenderer.enabled = false;

            // --- Stay hidden ---
            yield return new WaitForSeconds(hiddenDuration);

            if (!loop) break;
        }
    }

    private IEnumerator FadeMaterial(float start, float end, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float intensity = Mathf.Lerp(start, end, t);

            // Fade both color and emission smoothly
            mat.color = new Color(baseColor.r, baseColor.g, baseColor.b, intensity);
            mat.SetColor("_EmissionColor", baseEmission * intensity);

            yield return null;
        }
    }
}