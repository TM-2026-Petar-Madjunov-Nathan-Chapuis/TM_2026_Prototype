using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DamagesTakenHUD : MonoBehaviour
{
    [SerializeField] private UIDocument uIDocument;
    private VisualElement root;
    private VisualElement Background;
    private VisualElement Border;
    private VisualElement BloodNoise;
    private bool transitionIsRunnng;
    private int actualBorderWidth;    
    private int actualBloodPointsNumber;
    
    void Start()
    {
        root = uIDocument.rootVisualElement;
        Background = root.Q<VisualElement>("Background");
        Border = Background.Q<VisualElement>("Border");
        BloodNoise = Background.Q<VisualElement>("BloodNoise");

        Background.style.display = DisplayStyle.None;

        WhenDamagesTakenHUDTransitionEnd(TransitionEndEvent.GetPooled());
        Background.style.display = DisplayStyle.None;
    }
    
    public void DisplayDamagesTakenHUD(int borderWidth = 40, int bloodPointsNumber = 0)
    {
            actualBorderWidth = borderWidth;
            Border.style.borderTopWidth = actualBorderWidth;
            Border.style.borderLeftWidth = actualBorderWidth;
            Border.style.borderRightWidth = actualBorderWidth;
            Border.style.borderBottomWidth = actualBorderWidth;

            actualBloodPointsNumber = bloodPointsNumber;

            if(actualBloodPointsNumber >= 0)
            {
                BloodNoise.Clear();

                for(int i = 0; i < actualBloodPointsNumber; i++)
                {
                    CreateBloodPoint bloodPoint = new CreateBloodPoint($"bloodPoint{i}", Random.Range(32, 196), Random.Range(10, 85), Random.Range(10, 80), Random.Range(15, 50));
                    BloodNoise.Add(bloodPoint);
                }
                BloodNoise.style.display = DisplayStyle.Flex;
            }
            else
            {
                BloodNoise.style.display = DisplayStyle.None;
            }

            if (transitionIsRunnng == true)
            {
                Border.style.transitionProperty = new List<StylePropertyName>{new StylePropertyName("none")};
                BloodNoise.style.transitionProperty = new List<StylePropertyName>{new StylePropertyName("none")};
                Border.style.opacity = 1f;
                BloodNoise.style.opacity = 1f;

                Border.RegisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent); 
                BloodNoise.RegisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent);

            }
            else
            {
                Border.style.transitionProperty = new List<StylePropertyName>{new StylePropertyName("none")};
                BloodNoise.style.transitionProperty = new List<StylePropertyName>{new StylePropertyName("none")};
                Background.style.display = DisplayStyle.Flex;
                transitionIsRunnng = true;
                Border.style.opacity = 1f;
                BloodNoise.style.opacity = 1f;

                Border.schedule.Execute(() =>
                {
                    Border.style.transitionProperty = StyleKeyword.Null;
                    BloodNoise.style.transitionProperty = StyleKeyword.Null;
                    Border.style.opacity = 0f;
                    BloodNoise.style.opacity = 0f;
                }).StartingIn(20);

                Border.RegisterCallback<TransitionEndEvent>(WhenDamagesTakenHUDTransitionEnd);
                BloodNoise.RegisterCallback<TransitionEndEvent>(WhenDamagesTakenHUDTransitionEnd);
            }

    }
    void WhenDamagesTakenHUDTransitionEnd(TransitionEndEvent evt)
    {
        if (evt.target != Border)
        {
            return;
        }
        Border.UnregisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent);
        BloodNoise.UnregisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent);

        Background.style.display = DisplayStyle.None;
        Border.style.opacity = 1f;
        BloodNoise.style.opacity = 1f;
        transitionIsRunnng = false;

        Border.UnregisterCallback<TransitionEndEvent>(WhenDamagesTakenHUDTransitionEnd);
        BloodNoise.UnregisterCallback<TransitionEndEvent>(WhenDamagesTakenHUDTransitionEnd);

    }

    void WhenDamagesTakenHUDTransitionCancelEvent(TransitionCancelEvent evt)
    {
        if (evt.target != Border)
        {
            return;
        }
        transitionIsRunnng = false;
        DisplayDamagesTakenHUD(actualBorderWidth,actualBloodPointsNumber);

        Border.UnregisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent);
        BloodNoise.UnregisterCallback<TransitionCancelEvent>(WhenDamagesTakenHUDTransitionCancelEvent);
    }

    public class CreateBloodPoint : VisualElement
    {
        public CreateBloodPoint(string name, float colorAlpha, int xCordonate, int yCordonate, int radius)
        {
            style.backgroundColor = new Color (0.8f, 0.15f, 0.15f, colorAlpha/256);

            style.position = Position.Absolute;
            style.left = Length.Percent(xCordonate);
            style.top = Length.Percent(yCordonate);

            style.width = radius;
            style.height = radius;

            style.borderTopLeftRadius = 10000; // to be circular
            style.borderTopRightRadius = 10000;
            style.borderBottomRightRadius = 10000;
            style.borderBottomLeftRadius = 10000;

            pickingMode = PickingMode.Ignore;
        }
    }
}

