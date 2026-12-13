using System;
using System.Collections;
using TM.Input;
using TM.Misc;
using TM.Saving;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PauseMenuManager : MonoBehaviour, ISaveable
{
    [SerializeField] private UIDocument uIDocument;
    private VisualElement PauseMenu;
    private Button ReturnToGameButton;
    private Button SettingsButton;
    private Button SaveButton;
    private Button LoadButton; //temporary button
    private Button SaveAndQuitToMainMenuButton;
    private Button QuitGameButton;
    private VisualElement SettingsMenu;
    private Button BackFromSettingsToPause;
    private bool menuIsOpen;
    private bool settingsMenuIsOpen;
    private VisualElement root;

    [SerializeField] private BlurManager blurManager;
    private Material flipMaterial;
    [SerializeField] private Shader flipShader;
    private RenderTexture captureRT;
    private RenderTexture flippedRt;
    private RenderTexture blurredRT;

    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private SavingManager savingManager;


    public string UID => "PauseMenuManager";

    void Awake()
    {
        flipMaterial = new Material(flipShader);
    }
    void Start()
    {
        root = uIDocument.rootVisualElement;

        PauseMenu = root.Q<VisualElement>("MenuBackground");
        ReturnToGameButton = root.Q<VisualElement>("MenuBackground").Q<Button>("ReturnToGameButton");
        SettingsButton = root.Q<VisualElement>("MenuBackground").Q<Button>("SettingsButton");
        SaveButton = root.Q<VisualElement>("MenuBackground").Q<Button>("SaveButton");
        LoadButton = root.Q<VisualElement>("MenuBackground").Q<Button>("LoadButton"); //temporary button
        SaveAndQuitToMainMenuButton = root.Q<VisualElement>("MenuBackground").Q<Button>("SaveAndQuitToMainMenuButton");
        QuitGameButton = root.Q<VisualElement>("MenuBackground").Q<Button>("QuitGameButton");

        SettingsMenu = root.Q<VisualElement>("SettingsMenu");
        BackFromSettingsToPause = root.Q<VisualElement>("SettingsMenu").Q<Button>("BackFromSettingsToPause");

        menuIsOpen = true;
        ShowAndHidePauseMenu(new InputValues()); // ferme le menu au début

        settingsMenuIsOpen = true;
        OpenSettingsAction(new ClickEvent()); // ferme le menu au début
    }

    void OnEnable()
    {
        InputManager.Instance.RegisterListener("OpenPauseMenu", ShowAndHidePauseMenu, InputValueType.Button, true); //[ESCAPE]
    }
    void OnDisable()
    {
        InputManager.Instance.UnRegisterListener("OpenPauseMenu", ShowAndHidePauseMenu);
    }

    private void ShowPauseMenu()
    {
        uIDocument.rootVisualElement.style.display = DisplayStyle.Flex;
    }
    private void HidePauseMenu()
    {
        uIDocument.rootVisualElement.style.display = DisplayStyle.None;
    }
    void ShowAndHidePauseMenu(InputValues input)
    {
        if (menuIsOpen == true)
        {
            HidePauseMenu();
            GameStateManager.Instance.UnFreezeTime();
            inputActions.FindActionMap("Player").Enable();

            CursorManager.Instance.HideCursor();

            ReturnToGameButton.UnregisterCallback<ClickEvent>(ReturnToGameAction);
            SettingsButton.UnregisterCallback<ClickEvent>(OpenSettingsAction);
            SaveButton.UnregisterCallback<ClickEvent>(SaveAction);
            LoadButton.UnregisterCallback<ClickEvent>(LoadAction); //temporary button
            SaveAndQuitToMainMenuButton.UnregisterCallback<ClickEvent>(SaveAndQuitToMainMenuAction);
            QuitGameButton.UnregisterCallback<ClickEvent>(QuitGameAction);

            menuIsOpen = false;

            if (settingsMenuIsOpen == true)
            {
                ShowAndHideSettingsMenu();
            }

        }
        else if (Time.timeScale != 0f) // menuIsOpen == false
        {
            ShowPauseMenu();
            GameStateManager.Instance.FreezeTime();
            inputActions.FindActionMap("Player").Disable();
            inputActions.FindAction("Player/OpenPauseMenu").Enable();
            StartCoroutine(CaptureAndBlurBackground()); //wait till end of frame in a couroutine


            CursorManager.Instance.ShowCursor();

            ReturnToGameButton.RegisterCallback<ClickEvent>(ReturnToGameAction);
            SettingsButton.RegisterCallback<ClickEvent>(OpenSettingsAction);
            SaveButton.RegisterCallback<ClickEvent>(SaveAction);
            LoadButton.RegisterCallback<ClickEvent>(LoadAction); //temporary button
            SaveAndQuitToMainMenuButton.RegisterCallback<ClickEvent>(SaveAndQuitToMainMenuAction);
            QuitGameButton.RegisterCallback<ClickEvent>(QuitGameAction);

            menuIsOpen = true;
        }
    }

    void ShowAndHideSettingsMenu()
    {
        if (settingsMenuIsOpen == true)
        {
            SettingsMenu.style.display = DisplayStyle.None;
            PauseMenu.style.display = DisplayStyle.Flex;

            BackFromSettingsToPause.UnregisterCallback<ClickEvent>(OpenSettingsAction);

            settingsMenuIsOpen = false;
        }
        else // settingsMenuIsOpen == false
        {
            SettingsMenu.style.display = DisplayStyle.Flex;
            PauseMenu.style.display = DisplayStyle.None;

            BackFromSettingsToPause.RegisterCallback<ClickEvent>(OpenSettingsAction);

            settingsMenuIsOpen = true;
        }
    }


    void ReturnToGameAction(ClickEvent clickEvent)
    {
        ShowAndHidePauseMenu(new InputValues());
    }
    void OpenSettingsAction(ClickEvent clickEvent)
    {
        ShowAndHideSettingsMenu();
    }
    void SaveAction(ClickEvent clickEvent)
    {
        StartCoroutine(savingManager.Save());
        Debug.Log("saved succesfully");
    }
    void LoadAction(ClickEvent clickEvent) //temporary button
    {
        savingManager.Load();
        Debug.Log("loaded succesfully");
    }
    void SaveAndQuitToMainMenuAction(ClickEvent clickEvent)
    {
        StartCoroutine(savingManager.Save());
        SceneManager.LoadScene(0);
    }
    void QuitGameAction(ClickEvent clickEvent)
    {
        Application.Quit();
    }

    //copied from MenuUIManager

    private IEnumerator CaptureAndBlurBackground() //same as menuimanager.
    {
        HidePauseMenu();
        yield return new WaitForEndOfFrame(); //wait end of frame

        UpdateRenderTexture();

        ScreenCapture.CaptureScreenshotIntoRenderTexture(captureRT); //capture the game view

        Graphics.Blit(captureRT, flippedRt, flipMaterial); //flip the image cause somehow its flipped.
        blurredRT = blurManager.Blur(flippedRt); //blur the image
        root.style.backgroundImage = Background.FromRenderTexture(blurredRT);//apply to background
        ShowPauseMenu();
    }

    private void UpdateRenderTexture() //same as menuimanager
    {
        Vector2Int captureSize = BlurManager.GetCaptureSize();

        if (captureRT == null || captureRT.width != captureSize.x || captureRT.height != captureSize.y)
        {
            if (captureRT != null)
            {
                captureRT.Release();
            }
            captureRT = new RenderTexture(captureSize.x, captureSize.y, 0);
            captureRT.Create();
        }
        if (flippedRt == null || flippedRt.width != captureSize.x || flippedRt.height != captureSize.y)
        {
            if (flippedRt != null)
            {
                flippedRt.Release();
            }
            flippedRt = new RenderTexture(captureSize.x, captureSize.y, 0);
            flippedRt.Create();
        }
    }

    public object SaveData()
    {
        return null;
    }

    public void LoadData(string data)
    {
        menuIsOpen = true;
        ShowAndHidePauseMenu(new InputValues());
    }

    //until here

}