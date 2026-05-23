using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private RectTransform panelContent;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.25f;
    [SerializeField] private float scaleUpDuration = 0.2f;
    [SerializeField] private float scaleSettleDuration = 0.15f;
    [SerializeField] private float fadeOutDuration = 0.2f;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float overshootScale = 1.1f;

    private bool isPaused = false;

    private void Start()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(TogglePause);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            OpenPausePanel();
        }
        else
        {
            ClosePausePanel();
        }
    }

    private void OpenPausePanel()
    {
        if (pausePanel == null) return;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
        }

        if (panelContent != null)
        {
            panelContent.localScale = Vector3.one * startScale;
        }

        Sequence openSequence = DOTween.Sequence();
        openSequence.SetUpdate(true);

        if (panelCanvasGroup != null)
        {
            openSequence.Append(panelCanvasGroup.DOFade(1f, fadeInDuration).SetUpdate(true));
        }

        if (panelContent != null)
        {
            openSequence.Append(panelContent.DOScale(overshootScale, scaleUpDuration).SetEase(Ease.OutBack).SetUpdate(true));
            openSequence.Append(panelContent.DOScale(1f, scaleSettleDuration).SetEase(Ease.OutSine).SetUpdate(true));
        }

        openSequence.OnComplete(() =>
        {
            if (panelCanvasGroup != null)
            {
                panelCanvasGroup.interactable = true;
                panelCanvasGroup.blocksRaycasts = true;
            }
        });
    }

    private void ClosePausePanel()
    {
        if (pausePanel == null)
        {
            Time.timeScale = 1f;
            return;
        }

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;

            panelCanvasGroup.DOFade(0f, fadeOutDuration)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    pausePanel.SetActive(false);
                    Time.timeScale = 1f;
                });
        }
        else
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    private void OnMainMenuClicked()
    {
        Time.timeScale = 1f;

        DOTween.Kill(this);
        if (panelCanvasGroup != null) panelCanvasGroup.DOKill();
        if (panelContent != null) panelContent.DOKill();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;

        DOTween.Kill(this);
        if (panelCanvasGroup != null) panelCanvasGroup.DOKill();
        if (panelContent != null) panelContent.DOKill();
    }
}
