using UnityEngine;

public class GameManager : MonoBehaviour
{
    private GameObject _NearestInteractable;

    public string[] gameNames = { "Skeeball", "Darts", "Token Machine" };
    [SerializeField]
    private GameObject[] cameraList;
    private GameObject gameCamera;
    public GameObject player;
    public GameObject uiManager;
    [SerializeField]
    private UIManager uiScript;
    private MeshRenderer playerRender;
    private int _gameTokens = 0;
    public int GameTokens
    {
        get { return _gameTokens; }
        set
        {
            _gameTokens = value;
            uiScript.UpdateUI("tokenText", GameTokens);

        }
    }

    private bool _isPlayingGame = false;
    public bool IsPlayingGame
    {
        get { return _isPlayingGame; }
        set { _isPlayingGame = value; }
    }

    public GameObject NearestInteractable
    {
        get { return _NearestInteractable; }
        set
        {
            _NearestInteractable = value;

            if (value != null)
            {
                switch (value.name)
                {
                    case "Skeeball":
                        uiScript.UpdateUI("interactText", 0);

                        break;
                    case "ATM":
                        uiScript.UpdateUI("interactText", 2);

                        break;
                    case "DartBoard":
                        uiScript.UpdateUI("interactText", 1);

                        break;
                    default:
                        break;
                }
                uiScript.ToggleInteract();
            }
            else
            {
                uiScript.ToggleInteract();

            }

        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRender = player.GetComponent<MeshRenderer>();
        uiScript = uiManager.GetComponent<UIManager>();
        NearestInteractable = null;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlaySkeeball()
    {
        if (GameTokens > 0)
        {
            GameTokens -= 1;
            gameCamera = cameraList[1];
            Debug.Log("Starting Skeeball");
            gameCamera.SetActive(true);
            playerRender.enabled = false;
            IsPlayingGame = true;
        }
        else
        {
            Debug.Log("Not enough tokens");
        }
    }

    public void PlayDarts()
    {
        if (GameTokens > 0)
        {
            GameTokens -= 1;
            gameCamera = cameraList[2];
            Debug.Log("Starting Darts");
            gameCamera.SetActive(true);
            playerRender.enabled = false;
            IsPlayingGame = true;
        }
        else
        {
            Debug.Log("Not enough tokens");
        }
    }

    public void ExitGame()
    {
        Debug.Log("Exiting " + NearestInteractable.name);
        gameCamera.SetActive(false);
        playerRender.enabled = true;
        IsPlayingGame = false;
    }
}
