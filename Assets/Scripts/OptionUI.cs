using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionUI : MonoBehaviour
{
    public static OptionUI Instance { get; private set; }
    [SerializeField] private Button close;
    [SerializeField] private Button soundEffects;
    [SerializeField] private Button musicVolume;
    [SerializeField] private TextMeshProUGUI soundEffectsText;
    [SerializeField] private TextMeshProUGUI musicVolumeText;
    [SerializeField] private Button moveForwardButton;
    [SerializeField] private Button moveBackButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button cuttingButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private TextMeshProUGUI moveForwardButtonText;
    [SerializeField] private TextMeshProUGUI moveBackButtonText;
    [SerializeField] private TextMeshProUGUI moveRightButtonText;
    [SerializeField] private TextMeshProUGUI moveLeftButtonText;
    [SerializeField] private TextMeshProUGUI interactButtonText;
    [SerializeField] private TextMeshProUGUI cuttingButtonText;
    [SerializeField] private TextMeshProUGUI pauseButtonText;
    [SerializeField] private GameObject rebindingScreen;

    private void Awake()
    {
        if (Instance != null)
        {
            Instance = null;
        }
        Instance = this;
        close.onClick.AddListener(() =>
        {
            Hide();
        });
        soundEffects.onClick.AddListener(() =>
        {
            SoundManager.Instance.ChangeSo8undEffectVolume();
            UpdatedVisual();

        });
        musicVolume.onClick.AddListener(() =>
        {
            MusicManager.Instance.ChangeMusicVolume();
            UpdatedVisual();
        });
        moveForwardButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.MoveForwardKey);
            UpdatedVisual();
        });
        moveBackButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.MoveBackKey);
            UpdatedVisual();
        });
        moveLeftButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.MoveLeftKey);
            UpdatedVisual();
        });
        moveRightButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.MoveRightKey);
            UpdatedVisual();
        });
        interactButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.InteractKey);
            UpdatedVisual();
        });
        cuttingButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.CuttingKey);
            UpdatedVisual();
        });
        pauseButton.onClick.AddListener(() =>
        {
            SetRebindingKeys(GameInput.Bindings.PauseKey);
            UpdatedVisual();
        });
    }
    public void UpdatedVisual()
    {
        soundEffectsText.text = "Sound ERffect : " + Mathf.Ceil(SoundManager.Instance.GetVolume()).ToString();
        musicVolumeText.text = "Music Volume : " + Mathf.Ceil(MusicManager.Instance.GetVolume()).ToString();
        moveForwardButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.MoveForwardKey);
        moveBackButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.MoveBackKey);
        moveRightButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.MoveRightKey);
        moveLeftButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.MoveLeftKey);
        interactButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.InteractKey);
        cuttingButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.CuttingKey);
        pauseButtonText.text = GameInput.Instance.GetBindingKey(GameInput.Bindings.PauseKey);

    }
    
    private void Start()
    {
        Hide();
    }
    private void Update()
    {
         UpdatedVisual();

    }
    public void Hide()
    {
        transform.gameObject.SetActive(false);
    }
    public void Show()
    {
        transform.gameObject.SetActive(true);
    }
    private void ShowRebindingScreen()
    {
        rebindingScreen.SetActive(true);
    }
    private void HideRebindingScreen()
    {
        rebindingScreen.SetActive(false);
    }
    private void SetRebindingKeys(GameInput.Bindings bindings)
    {
        ShowRebindingScreen();
        GameInput.Instance.RibindingsKeys(bindings, HideRebindingScreen);
        UpdatedVisual();
    }


}
