using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ExplosionEffect : MonoBehaviour
{
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float startScale = 0.5f;
    [SerializeField] private float endScale = 1.8f;

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    private Color originalColor;
    private float elapsed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        originalColor = spriteRenderer.color;

        transform.localScale = originalScale * startScale;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(elapsed / duration);

        transform.localScale = originalScale *
            Mathf.Lerp(startScale, endScale, progress);

        Color color = originalColor;
        color.a = originalColor.a * (1f - progress);
        spriteRenderer.color = color;

        if (progress >= 1f)
        {
            Destroy(gameObject);
        }
    }
}