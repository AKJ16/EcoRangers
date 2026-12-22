using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Tangan kecil yang memperagakan cara main di panel tutorial (drag / tap), berulang terus.
// Terpasang di tiap panel "Milestone 0-5". Hanya visual: tidak memengaruhi gameplay.
// Gambar tangan & salinan sampah dibuat lewat kode, jadi tidak ada objek tambahan di scene.
public class TutorialHandDemo : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public RectTransform item;      // yang diambil / di-tap
        public RectTransform target;    // tujuan drag (kosongkan kalau cuma tap)
        public int taps;                // > 0 = tap sebanyak ini, bukan drag
    }

    // Attributes

    [SerializeField] private Step[] steps;
    [SerializeField] private Sprite openHand;
    [SerializeField] private Sprite grabHand;
    [SerializeField] private float startDelay = 2.4f;     // tunggu animasi panel selesai
    [SerializeField] private float dragTime = 0.8f;
    [SerializeField] private float pauseTime = 0.35f;
    [SerializeField] private float handSize = 95f;

    private RectTransform hand;
    private Image handImage;
    private RectTransform ghost;
    private Image ghostImage;
    private CanvasGroup rootGroup;

    // Methods

    private void OnEnable()
    {
        if (steps == null || steps.Length == 0) return;

        if (transform.parent != null)
        {
            rootGroup = transform.parent.GetComponentInParent<CanvasGroup>();
        }
        StartCoroutine(Loop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        Hide();
    }

    private IEnumerator Loop()
    {
        // Waktu pakai unscaled karena game di-pause (timeScale 0) selama tutorial
        yield return new WaitForSecondsRealtime(startDelay);
        CreateVisuals();

        while (true)
        {
            for (int i = 0; i < steps.Length; i++)
            {
                // Panel sudah ditutup: berhenti
                if (rootGroup != null && rootGroup.alpha <= 0f)
                {
                    Hide();
                    yield break;
                }

                if (steps[i] == null || steps[i].item == null) continue;

                if (steps[i].taps > 0)
                {
                    yield return Tap(steps[i]);
                }
                else if (steps[i].target != null)
                {
                    yield return Drag(steps[i]);
                }

                Hide();
                yield return new WaitForSecondsRealtime(pauseTime);
            }
        }
    }

    private IEnumerator Drag(Step step)
    {
        Vector3 from = LocalPos(step.item);
        Vector3 to = LocalPos(step.target);

        // 1. Tangan terbuka muncul di atas sampah
        ShowHand(openHand, from);
        yield return Fade(0.2f);

        // 2. Genggam: salinan sampah ikut tangan
        Image source = step.item.GetComponent<Image>();
        ghostImage.sprite = source != null ? source.sprite : null;
        ghostImage.enabled = ghostImage.sprite != null;
        ghost.sizeDelta = step.item.rect.size;
        ghost.localRotation = step.item.localRotation;
        ghost.localScale = Vector3.one * 1.1f;
        ghost.localPosition = from;
        ghost.gameObject.SetActive(true);
        handImage.sprite = grabHand;
        yield return new WaitForSecondsRealtime(0.15f);

        // 3. Geser ke tujuan
        float elapsed = 0f;
        while (elapsed < dragTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / dragTime);
            Vector3 pos = Vector3.Lerp(from, to, t);
            ghost.localPosition = pos;
            hand.localPosition = pos;
            yield return null;
        }

        // 4. Lepas: sampah mengecil masuk ke tujuan
        handImage.sprite = openHand;
        elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.unscaledDeltaTime;
            ghost.localScale = Vector3.one * Mathf.Lerp(1.1f, 0f, elapsed / 0.2f);
            yield return null;
        }
        ghost.gameObject.SetActive(false);
        yield return new WaitForSecondsRealtime(0.15f);
    }

    private IEnumerator Tap(Step step)
    {
        ShowHand(openHand, LocalPos(step.item));
        yield return Fade(0.2f);

        for (int i = 0; i < step.taps; i++)
        {
            handImage.sprite = grabHand;
            hand.localScale = Vector3.one * 0.8f;
            yield return new WaitForSecondsRealtime(0.13f);
            handImage.sprite = openHand;
            hand.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(0.2f);
        }
    }

    private IEnumerator Fade(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            handImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
    }

    private void ShowHand(Sprite sprite, Vector3 position)
    {
        handImage.sprite = sprite;
        handImage.color = new Color(1f, 1f, 1f, 0f);
        hand.localScale = Vector3.one;
        hand.localPosition = position;
        hand.gameObject.SetActive(true);
    }

    private void Hide()
    {
        if (hand != null) hand.gameObject.SetActive(false);
        if (ghost != null) ghost.gameObject.SetActive(false);
    }

    private Vector3 LocalPos(RectTransform rect)
    {
        Vector3 pos = transform.InverseTransformPoint(rect.position);
        pos.z = 0f;
        return pos;
    }

    private void CreateVisuals()
    {
        if (hand != null) return;

        ghost = CreateImage("Demo Ghost", out ghostImage);
        hand = CreateImage("Demo Hand", out handImage);   // terakhir = paling depan
        hand.sizeDelta = new Vector2(handSize, handSize);
        handImage.preserveAspect = true;
        Hide();
    }

    private RectTransform CreateImage(string objectName, out Image image)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform));
        go.transform.SetParent(transform, false);
        image = go.AddComponent<Image>();
        image.raycastTarget = false;
        return (RectTransform)go.transform;
    }
}
