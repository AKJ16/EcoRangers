using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Buku panduan bergambar "How to Sort" di Main Menu.
// Terpasang di objek "How To Sort Guide" (scene MainMenu, di bawah Canvas Menu).
// Tombol: Open (menu), Next, Back, Close. Keyboard: panah kiri/kanan dan Esc.
public class HowToSortGuide : MonoBehaviour
{
    // Attributes

    [SerializeField] private UIMenuTransition transition;
    [SerializeField] private GameObject[] pages;
    [SerializeField] private GameObject backButton;
    [SerializeField] private TextMeshProUGUI nextText;
    [SerializeField] private TextMeshProUGUI pageText;
    [SerializeField] private string nextLabel = "Next";
    [SerializeField] private string doneLabel = "Done!";
    [SerializeField] private float firstPageDelay = 0.8f;   // tunggu panel turun
    [SerializeField] private float pageDelay = 0.05f;

    private int current;
    private bool isOpen;

    // Methods

    private void Awake()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null) pages[i].SetActive(false);
        }
    }

    private void Update()
    {
        if (!isOpen) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame) Close();
        else if (keyboard.rightArrowKey.wasPressedThisFrame && current < pages.Length - 1) Next();
        else if (keyboard.leftArrowKey.wasPressedThisFrame) Back();
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

        // Lepas fokus dari tombol menu supaya Enter tidak menekannya lagi di belakang panel
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        transition.Show();
        ShowPage(0, firstPageDelay);
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        transition.Hide();
    }

    public void Next()
    {
        if (!isOpen) return;

        if (current >= pages.Length - 1)
        {
            Close();
            return;
        }
        ShowPage(current + 1, pageDelay);
    }

    public void Back()
    {
        if (!isOpen || current <= 0) return;
        ShowPage(current - 1, pageDelay);
    }

    private void ShowPage(int index, float delay)
    {
        current = index;

        // Matikan semua dulu supaya animasi & peragaan tangan mulai dari awal
        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null) pages[i].SetActive(false);
        }

        if (backButton != null) backButton.SetActive(index > 0);
        if (nextText != null) nextText.text = index == pages.Length - 1 ? doneLabel : nextLabel;
        if (pageText != null) pageText.text = (index + 1) + " / " + pages.Length;

        GameObject page = pages[index];
        if (page == null) return;
        page.SetActive(true);

        // Animasi muncul yang sama dengan panel tutorial di gameplay
        if (!page.TryGetComponent(out TutorialPanelAnimator animator))
        {
            animator = page.AddComponent<TutorialPanelAnimator>();
        }
        animator.Play(delay);
    }
}
