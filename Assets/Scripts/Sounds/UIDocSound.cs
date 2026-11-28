using UnityEngine;
using UnityEngine.UIElements;

public class UIDocSounds : MonoBehaviour
{
    public UIDocument document;
    public AudioSource audioSource;
    private VisualElement root;

    public void OnEnable()
    {
        root = document.rootVisualElement;

        root.RegisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);
        root.RegisterCallback<MouseEnterEvent>(OnHover, TrickleDown.TrickleDown);
    }

    public void OnDisable()
    {
        root.UnregisterCallback<ClickEvent>(OnClick, TrickleDown.TrickleDown);

        root.UnregisterCallback<MouseEnterEvent>(OnHover, TrickleDown.TrickleDown);
    }

    public void OnClick(ClickEvent evt) //loops thorugh parents to find a button, then play the soubnds
    {
        VisualElement element = evt.target as VisualElement;

        while (element != null)
        {
            if (element is Button button)
            {
                if (button.enabledInHierarchy && !button.ClassListContains("no-click-sound"))
                {
                    audioSource.PlayOneShot(SoundsManager.Instance.playerButtonClick);
                }
                return;
            }
            element = element.parent;
        }
    }

    public void OnHover(MouseEnterEvent evt)
    {
        if (evt.target is Button button && button.enabledInHierarchy)
        {
            audioSource.PlayOneShot(SoundsManager.Instance.playerButtonHover);
        }
    }
}