
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class AirbrushRadialMenu : MonoBehaviour
{
    [Header("Airbrush")]
    [SerializeField] private AirbrushPaint airbrush;

    [Header("Menu")]
    [SerializeField] private GameObject radialCanvas;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject colourMenu;
    [SerializeField] private GameObject valueMenu;

    [SerializeField] private Image[] segments;
    [SerializeField] private Image[] colourSegments;

    [SerializeField] private TMP_Text centreText;
    [SerializeField] private TMP_Text valueText;

    [Header("Input")]
    [SerializeField] private InputActionReference openMenuAction;
    [SerializeField] private InputActionReference navigateAction;
    [SerializeField] private InputActionReference confirmAction;

    [Header("Appearance")]
    [SerializeField] private Color normalColour = Color.gray;
    [SerializeField] private Color highlightedColour = Color.cyan;

    [Header("Settings")]
    [SerializeField] private float deadzone = 0.4f;
    [SerializeField] private float adjustmentInterval = 0.15f;

    [SerializeField]
    private Color[] availableColours =
    {
        Color.red,
        Color.yellow,
        Color.green,
        Color.cyan,
        Color.blue,
        Color.magenta,
        Color.white,
        Color.black
    };

    private enum MenuProperty
    {
        PaintColour,
        SprayDistance,
        SprayAngle,
        SprayRate,
        BrushSize
    }

    private enum MenuState
    {
        Main,
        ColourSelection,
        ValueAdjustment
    }

    private MenuState currentState = MenuState.Main;
    private MenuProperty selectedProperty;

    private int selectedIndex = -1;
    private int selectedColourIndex = -1;

    private bool menuOpen;
    private float adjustmentTimer;

    private void OnEnable()
    {
        openMenuAction.action.Enable();
        navigateAction.action.Enable();
        confirmAction.action.Enable();
    }

    private void OnDisable()
    {
        CloseMenu();

        openMenuAction.action.Disable();
        navigateAction.action.Disable();
        confirmAction.action.Disable();
    }

    private void Start()
    {
        CloseMenu();
    }

    private void Update()
    {
        if (openMenuAction.action.WasPressedThisFrame())
        {
            if (menuOpen)
            {
                CloseMenu();
            }
            else
            {
                OpenMenu();
            }
        }


        Vector2 input = navigateAction.action.ReadValue<Vector2>();

        switch (currentState)
        {
            case MenuState.Main:

                UpdateMainMenu(input);

                break;

            case MenuState.ColourSelection:

                UpdateColourMenu(input);

                break;

            case MenuState.ValueAdjustment:

                UpdateValueMenu(input);

                break;
        }
    }

    private void OpenMenu()
    {
        menuOpen = true;

        radialCanvas.SetActive(true);

        airbrush.SetMenuOpen(true);

        ReturnToMainMenu();
    }

    private void CloseMenu()
    {
        menuOpen = false;

        radialCanvas.SetActive(false);

        airbrush.SetMenuOpen(false);
    }

    private void ReturnToMainMenu()
    {
        currentState = MenuState.Main;

        selectedIndex = -1;

        mainMenu.SetActive(true);
        colourMenu.SetActive(false);
        valueMenu.SetActive(false);

        centreText.text = "Airbrush Settings";

        HighlightSegment(-1);
    }

    private int GetSelectedSegment(
        Vector2 input, int segmentCount)
    {
        if (input.magnitude < deadzone ||
            segmentCount <= 0)
        {
            return -1;
        }

        float angle =
            Mathf.Atan2(input.x, input.y)
            * Mathf.Rad2Deg;

        float segmentAngle = 360f / segmentCount;

        angle = Mathf.Repeat(
            angle + segmentAngle / 2f,
            360f
        );

        return Mathf.FloorToInt(
            angle / segmentAngle
        );
    }

    private void UpdateMainMenu(Vector2 input)
    {
        int newIndex = GetSelectedSegment(
            input, segments.Length
        );

        // Only change selection when the stick
        // is outside the deadzone
        if (newIndex >= 0)
        {
            selectedIndex = newIndex;
        }

        HighlightSegment(selectedIndex);

        if (selectedIndex < 0)
        {
            centreText.text = "Airbrush Settings";
            return;
        }

        selectedProperty =
            (MenuProperty)selectedIndex;

        centreText.text =
            selectedProperty.ToString();

        if (confirmAction.action.WasPressedThisFrame())
        {
            OpenPropertyMenu();
        }
    }

    private void HighlightSegment(int index)
    {
        for (int i = 0; i < segments.Length; i++)
        {
            segments[i].color =
                i == index
                ? highlightedColour
                : normalColour;
        }
    }

    private void OpenPropertyMenu()
    {
        mainMenu.SetActive(false);

        if (selectedProperty == MenuProperty.PaintColour)
        {
            currentState = MenuState.ColourSelection;

            selectedColourIndex = -1;

            colourMenu.SetActive(true);
        }
        else
        {
            currentState = MenuState.ValueAdjustment;

            adjustmentTimer = adjustmentInterval;

            valueMenu.SetActive(true);

            UpdateValueText();
        }
    }

    private void UpdateColourMenu(Vector2 input)
    {
        int newIndex = GetSelectedSegment(
            input, availableColours.Length
        );

        // Retain the last selected colour
        if (newIndex >= 0)
        {
            selectedColourIndex = newIndex;
        }

        for (int i = 0; i < colourSegments.Length; i++)
        {
            float scale =
                i == selectedColourIndex ? 1.1f : 1f;

            colourSegments[i].transform.localScale =
                Vector3.one * scale;
        }

        if (selectedColourIndex >= 0 &&
            confirmAction.action.WasPressedThisFrame())
        {
            airbrush.SetPaintColour(
                availableColours[selectedColourIndex]
            );

            ReturnToMainMenu();
        }
    }

    private void UpdateValueMenu(Vector2 input)
    {
        if (confirmAction.action.WasPressedThisFrame())
        {
            ReturnToMainMenu();
            return;
        }

        adjustmentTimer -= Time.deltaTime;

        if (Mathf.Abs(input.x) < deadzone ||
            adjustmentTimer > 0f)
        {
            return;
        }

        float direction = Mathf.Sign(input.x);

        AdjustProperty(direction);

        adjustmentTimer = adjustmentInterval;

        UpdateValueText();
    }

    private void AdjustProperty(float direction)
    {
        switch (selectedProperty)
        {
            case MenuProperty.SprayDistance:

                airbrush.SetSprayDistance(
                    airbrush.GetSprayDistance()
                    + direction * 0.5f
                );

                break;

            case MenuProperty.SprayAngle:

                airbrush.SetSprayAngle(
                    airbrush.GetSprayAngle()
                    + direction * 1f
                );

                break;

            case MenuProperty.SprayRate:

                airbrush.SetSprayRate(
                    airbrush.GetSprayRate()
                    + direction * 5f
                );

                break;

            case MenuProperty.BrushSize:

                airbrush.SetBrushSize(
                    airbrush.GetBrushSize()
                    + direction * 0.01f
                );

                break;
        }
    }

    private void UpdateValueText()
    {
        switch (selectedProperty)
        {
            case MenuProperty.SprayDistance:

                valueText.text =
                    $"Spray Distance\n" +
                    $"{airbrush.GetSprayDistance():F1} m";

                break;

            case MenuProperty.SprayAngle:

                valueText.text =
                    $"Spray Angle\n" +
                    $"{airbrush.GetSprayAngle():F0}°";

                break;

            case MenuProperty.SprayRate:

                valueText.text =
                    $"Spray Rate\n" +
                    $"{airbrush.GetSprayRate():F0} / sec";

                break;

            case MenuProperty.BrushSize:

                valueText.text =
                    $"Brush Size\n" +
                    $"{airbrush.GetBrushSize():F2} m";

                break;
        }
    }
}
