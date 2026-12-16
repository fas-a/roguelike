
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class UIHoverButton : MonoBehaviour, 
    IPointerEnterHandler, 
    IPointerExitHandler
{
    [Header("Hover Settings")]
    [SerializeField] private Image buttonImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hoverColor = Color.gray;

    [Header("Animation Settings")]
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float animationDuration = 0.15f;
    
    [Header("Audio")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (buttonImage == null)
            buttonImage = GetComponent<Image>();
        originalScale = transform.localScale;
        buttonImage.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Animate(hoverColor, originalScale * hoverScale);
        if (hoverSound != null)
            AudioManager.Instance?.PlaySFX(hoverSound);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Animate(normalColor, originalScale);
    }

    private void Animate(Color targetColor, Vector3 targetScale)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(
            AnimateTransition(targetColor, targetScale)
        );
    }

    private IEnumerator AnimateTransition(Color targetColor, Vector3 targetScale)
    {
        Color startColor = buttonImage.color;
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            t = Mathf.SmoothStep(0f, 1f, t);
            buttonImage.color = Color.Lerp(startColor, targetColor, t);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        buttonImage.color = targetColor;
        transform.localScale = targetScale;
        animationCoroutine = null;
    }

    public void OnClick()
    {
        if (clickSound != null)
            AudioManager.Instance?.PlaySFX(clickSound);
    }
}
