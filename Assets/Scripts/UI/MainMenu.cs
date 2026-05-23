using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private RectTransform titleText;
    [SerializeField] private CanvasGroup buttonsGroup;

    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "MainScene";

    [Header("Animation Settings")]
    [SerializeField] private float buttonsFadeInDelay = 0.3f;
    [SerializeField] private float buttonsFadeInDuration = 0.5f;
    [SerializeField] private float buttonsFadeOutDuration = 0.3f;
    [SerializeField] private float buttonPunchDuration = 0.3f;
    [SerializeField] private float buttonPunchAmount = 0.2f;

    private void Start()
    {
        PlayIntroAnimations();
        SetupButtonListeners();
    }

    private void PlayIntroAnimations()
    {
        if (titleText != null)
        {
            titleText.localScale = Vector3.one;

            Sequence titleSequence = DOTween.Sequence();
            titleSequence.Append(titleText.DOScale(1.2f, 0.3f).SetEase(Ease.OutBack));
            titleSequence.Append(titleText.DOScale(0.9f, 0.2f).SetEase(Ease.InOutSine));
            titleSequence.Append(titleText.DOScale(1.0f, 0.2f).SetEase(Ease.OutBack));
        }

        if (buttonsGroup != null)
        {
            buttonsGroup.alpha = 0f;
            buttonsGroup.interactable = false;
            buttonsGroup.blocksRaycasts = false;

            buttonsGroup.DOFade(1f, buttonsFadeInDuration)
                .SetDelay(buttonsFadeInDelay)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    buttonsGroup.interactable = true;
                    buttonsGroup.blocksRaycasts = true;
                });
        }
    }

    private void SetupButtonListeners()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }
    }

    private void OnPlayClicked()
    {
        if (buttonsGroup != null)
        {
            buttonsGroup.interactable = false;
            buttonsGroup.blocksRaycasts = false;
        }

        RectTransform playButtonRect = playButton.GetComponent<RectTransform>();
        playButtonRect.DOKill();
        playButtonRect.DOPunchScale(Vector3.one * buttonPunchAmount, buttonPunchDuration);

        if (buttonsGroup != null)
        {
            buttonsGroup.DOFade(0f, buttonsFadeOutDuration)
                .SetDelay(buttonPunchDuration)
                .SetEase(Ease.InQuad)
                .OnComplete(() => SceneManager.LoadScene(gameSceneName));
        }
        else
        {
            DOVirtual.DelayedCall(buttonPunchDuration, () => SceneManager.LoadScene(gameSceneName));
        }
    }

    private void OnQuitClicked()
    {
        if (buttonsGroup != null)
        {
            buttonsGroup.interactable = false;
            buttonsGroup.blocksRaycasts = false;
        }

        RectTransform quitButtonRect = quitButton.GetComponent<RectTransform>();
        quitButtonRect.DOKill();
        quitButtonRect.DOPunchScale(Vector3.one * buttonPunchAmount, buttonPunchDuration)
            .OnComplete(() =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
        if (titleText != null) titleText.DOKill();
        if (buttonsGroup != null) buttonsGroup.DOKill();
        if (playButton != null) playButton.GetComponent<RectTransform>().DOKill();
        if (quitButton != null) quitButton.GetComponent<RectTransform>().DOKill();
    }
}
