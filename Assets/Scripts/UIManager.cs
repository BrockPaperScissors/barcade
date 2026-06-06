using UnityEngine;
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
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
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
}
