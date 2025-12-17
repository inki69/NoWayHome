using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Button))]
public class HorrorButtonFX : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    ISelectHandler,
    IDeselectHandler,
    ISubmitHandler
{
    private Button button;
    private Vector3 originalScale;
    private Image image;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip hoverSound;
    private AudioSource audioSource;

    [Header("Colors")]
    public Color normalColor = new Color(0.6f, 0.6f, 0.6f);
    public Color hoverColor = new Color(0.8f, 0.1f, 0.1f);
    public Color pressedColor = new Color(0.4f, 0f, 0f);

    [Header("Hover FX")]
    public float hoverScale = 1.05f;
    public float flickerIntensity = 0.02f;
    public float flickerSpeed = 25f;

    [Header("Click FX")]
    public float clickScale = 0.9f;
    public float clickRecoverSpeed = 12f;

    private Coroutine flickerRoutine;

    void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        originalScale = transform.localScale;

        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.ignoreListenerPause = true;

        ApplyColors();
    }

    void ApplyColors()
    {
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock cb = button.colors;
        cb.normalColor = normalColor;
        cb.highlightedColor = hoverColor;
        cb.pressedColor = pressedColor;
        cb.selectedColor = hoverColor;
        button.colors = cb;
    }

    private void StartHoverEffect()
    {
        if (flickerRoutine != null) StopCoroutine(flickerRoutine);
        flickerRoutine = StartCoroutine(HoverFlicker());
        if (hoverSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }

    private void StopHoverEffect()
    {
        if (flickerRoutine != null) StopCoroutine(flickerRoutine);
        transform.localScale = originalScale;
    }

    public void OnPointerEnter(PointerEventData eventData) => StartHoverEffect();
    public void OnPointerExit(PointerEventData eventData) => StopHoverEffect();
    public void OnSelect(BaseEventData eventData) => StartHoverEffect();
    public void OnDeselect(BaseEventData eventData) => StopHoverEffect();

    IEnumerator HoverFlicker()
    {
        while (true)
        {
            float flicker = Mathf.Sin(Time.unscaledTime * flickerSpeed) * flickerIntensity;
            transform.localScale = originalScale * (hoverScale + flicker);
            yield return null;
        }
    }

    public void OnPointerDown(PointerEventData eventData) => clickIt();
    public void OnSubmit(BaseEventData eventData) => clickIt();

    public void clickIt()
    {
        if (!button.interactable) return;

        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }

        transform.localScale = originalScale * clickScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!button.interactable) return;
        StartCoroutine(RecoverScale());
    }

    IEnumerator RecoverScale()
    {
        while (Vector3.Distance(transform.localScale, originalScale) > 0.01f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * clickRecoverSpeed);
            yield return null;
        }
        transform.localScale = originalScale;
    }
}