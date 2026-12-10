using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using Button = UnityEngine.UIElements.Button;
using UnityEngine.SceneManagement;
using TM.Saving;
using TM.Input;

public class DeathScreenManager : MonoBehaviour
{
    [SerializeField] private UIDocument uIDocument;
    private VisualElement root;
    private VisualElement DeathScreenBackground;
    private Button GiveUpButton;
    private Button TryAgainButton;

    private bool DeathScreenIsVisible;

    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private SavingManager savingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        root = uIDocument.rootVisualElement;

        DeathScreenBackground = root.Q<VisualElement>("Background");
        GiveUpButton = DeathScreenBackground.Q<Button>("GiveUpButton");
        TryAgainButton = DeathScreenBackground.Q<Button>("TryAgainButton");

        DeathScreenIsVisible = true;
        DisplayDeathScreen();

    }

    public void DisplayDeathScreen(string meurtrier = "???")
    {   
        Debug.Log("here");
        if(DeathScreenIsVisible == false)
        {
            DeathScreenBackground.style.display = DisplayStyle.Flex;
            GameStateManager.Instance.FreezeTime();
            inputActions.FindActionMap("Player").Disable();
            CursorManager.Instance.ShowCursor();

            GiveUpButton.RegisterCallback<ClickEvent>(GiveUpButtonAction);
            TryAgainButton.RegisterCallback<ClickEvent>(TryAgainButtonAction);

            DeathScreenIsVisible = true;
        }

        else if(DeathScreenIsVisible == true)
        {
            DeathScreenBackground.style.display = DisplayStyle.None;
            GameStateManager.Instance.UnFreezeTime();
            inputActions.FindActionMap("Player").Enable();
            CursorManager.Instance.HideCursor();

            GiveUpButton.UnregisterCallback<ClickEvent>(GiveUpButtonAction);
            TryAgainButton.UnregisterCallback<ClickEvent>(TryAgainButtonAction);

            DeathScreenIsVisible = false;
        }
    }

    void GiveUpButtonAction(ClickEvent clickEvent)
    {

        if(DeathScreenIsVisible == true) //for security
        {
            DisplayDeathScreen();
            CursorManager.Instance.ShowCursor();


            savingManager.Save();
            SceneManager.LoadScene(0);
        }
            
    }
    void TryAgainButtonAction(ClickEvent clickEvent)
    {
        if(DeathScreenIsVisible == true) //for security
        {
            DisplayDeathScreen();
        }
    }
}
