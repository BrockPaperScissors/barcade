using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private TMP_Text tokenText;
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private TMP_Text interactText;
    [SerializeField]
    private GameObject interactPanel;
    [SerializeField]
    private GameObject dartsPanel;
    [SerializeField]
    private GameObject skeeballPanel;
    [SerializeField]
    private Slider sliderHorizontal;
    [SerializeField]
    private Slider sliderVertical;
    [SerializeField]
    private float horizontalSliderValue = 0f;
    [SerializeField]
    private float verticalSliderValue = 0f;
    [SerializeField]
    private float powerSliderValue = 0f;
    public float HorizontalSliderValue
    {
        get { return horizontalSliderValue; }
        private set { horizontalSliderValue = value; }
    }
    public float VerticalSliderValue
    {
        get { return verticalSliderValue; }
        private set { verticalSliderValue = value; }
    }
    public float PowerSliderValue
    {
        get { return powerSliderValue; }
        private set { powerSliderValue = value; }
    }

    [SerializeField]
    private Slider sliderPower;

    private float sliderSpeed = 2f;
    private bool slidingUp = true;
    private float sliderValue = 0f;

    private enum ActiveSlider
    {
        HORIZONTAL,
        VERTICAL,
        POWER,
        DONE
    }

    private ActiveSlider currentSlider = ActiveSlider.HORIZONTAL;
    private GameObject activeGameSlider;
    [SerializeField]
    private GameObject[] dartSliders;
    [SerializeField]
    private GameObject[] skeeballSliders;

    public List<GameObject[]> gameSliders;
    private GameObject[] activeGameSliders;

    public GameObject[] ActiveGameSliders
    {
        get { return activeGameSliders; }
        set
        {
            activeGameSliders = value;
            activeGameSlider = activeGameSliders[0];
        }
    }

    [SerializeField]
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gameSliders = new List<GameObject[]>();
        gameSliders.Add(skeeballSliders);
        gameSliders.Add(dartSliders);
    }

    void Update()
    {
        if (gameManager.IsPlayingGame)
        {
            if (currentSlider == ActiveSlider.DONE)
            {

                return;
            }
            else
            {

                MoveSlider();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                GetSliderValue();
            }
        }

    }
    public void UpdateUI(string textFieldName, int value)
    {
        switch (textFieldName)
        {
            case "tokenText":
                tokenText.text = (value.ToString());
                break;
            case "scoreText":
                scoreText.text = (value.ToString());
                break;
            case "interactText":
                interactText.text = gameManager.gameNames[value];
                break;
            default:
                break;
        }
    }

    public void ToggleInteract()
    {
        interactPanel.SetActive(!interactPanel.activeSelf);
    }

    private void MoveSlider()
    {

        if (slidingUp)
        {
            sliderValue += Time.deltaTime * sliderSpeed;
            if (sliderValue >= 1f)
            {
                slidingUp = false;
            }
        }
        else
        {
            sliderValue -= Time.deltaTime * sliderSpeed;
            if (sliderValue <= 0f)
            {
                slidingUp = true;
            }
        }

        switch (currentSlider)
        {
            case ActiveSlider.HORIZONTAL:
                sliderHorizontal.value = sliderValue;
                break;
            case ActiveSlider.VERTICAL:
                sliderVertical.value = sliderValue;
                break;
            case ActiveSlider.POWER:
                sliderPower.value = sliderValue;
                break;
            default:
                break;
        }
    }

    private void GetSliderValue()
    {
        switch (currentSlider)
        {
            case ActiveSlider.HORIZONTAL:
                HorizontalSliderValue = sliderValue;

                if (gameManager.currentGame == 0)
                {
                    gameManager.skeeballThrowData[0] = HorizontalSliderValue;
                    currentSlider = ActiveSlider.POWER;

                }
                else
                {
                    gameManager.dartsThrowData[0] = HorizontalSliderValue;
                    currentSlider = ActiveSlider.VERTICAL;
                }
                ResetSlider();
                activeGameSlider = activeGameSliders[1];
                ToggleSlider(activeGameSlider);

                break;

            case ActiveSlider.VERTICAL:
                VerticalSliderValue = sliderValue;
                gameManager.dartsThrowData[1] = VerticalSliderValue;
                ResetSlider();
                currentSlider = ActiveSlider.POWER;
                activeGameSlider = activeGameSliders[2];
                ToggleSlider(activeGameSlider);
                break;

            case ActiveSlider.POWER:
                PowerSliderValue = sliderValue;
                if (gameManager.currentGame == 0)
                {
                    gameManager.skeeballThrowData[1] = PowerSliderValue;
                    gameManager.PlaySkeeball(gameManager.skeeballThrowData);
                }
                else
                {
                    gameManager.dartsThrowData[2] = PowerSliderValue;
                    gameManager.PlayDarts(gameManager.dartsThrowData);
                }
                ToggleSlider(activeGameSlider);
                currentSlider = ActiveSlider.DONE;
                break;

            default:
                break;

        }
    }

    private void ResetSlider()
    {
        sliderValue = 0f;
        slidingUp = true;
        ToggleSlider(activeGameSlider);

    }

    public void ToggleGameUI()
    {
        switch (gameManager.currentGame)
        {
            case 0:
                skeeballPanel.SetActive(!skeeballPanel.activeSelf);


                break;
            case 1:
                dartsPanel.SetActive(!dartsPanel.activeSelf);

                break;
            default:
                break;

        }
    }

    public void ToggleSlider(GameObject slider)
    {
        slider.SetActive(!slider.activeSelf);
    }
}
