using UnityEngine;


public class GameManager : MonoBehaviour
{
    private GameObject _NearestInteractable;
    public GameObject dartPrefab;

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

    public int currentGame;
    public GameObject dartsTargetZone;
    public GameObject dartsAimPoint;
    private Vector3 playerPos;
    private Vector3 aimPos;
    public float[] dartsThrowData = { 0f, 0f, 0f };
    public float[] skeeballThrowData = { 0f, 0f };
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

    public void PlaySkeeball(float[] positionData)
    {
        Debug.Log(positionData);
    }

    public void PlayDarts(float[] positionData)
    {
        Vector3 offset = new Vector3(.5f, 1f, -.5f);
        Vector3 spawnPos;
        Vector3 dartTarget;
        Vector3 throwForce;
        GameObject tempDart;
        Rigidbody dartRB;

        playerPos = player.transform.position;
        spawnPos = playerPos + offset;
        aimPos = new Vector3(positionData[1], 0, 0 - positionData[0]);

        dartsAimPoint.transform.localPosition += aimPos;

        tempDart = Instantiate(dartPrefab, spawnPos, dartPrefab.transform.rotation);
        tempDart.AddComponent<Rigidbody>();
        dartRB = tempDart.GetComponent<Rigidbody>();

        dartTarget = (dartsAimPoint.transform.position - spawnPos).normalized;
        throwForce = dartTarget * positionData[2] * 20f;
        tempDart.transform.LookAt(dartTarget);
        dartRB.AddForce(throwForce, ForceMode.Impulse);


        Debug.DrawLine(dartsAimPoint.transform.position, spawnPos, Color.red, 10f);



    }

    public void ExitGame()
    {
        Debug.Log("Exiting " + NearestInteractable.name);
        gameCamera.SetActive(false);
        playerRender.enabled = true;
        IsPlayingGame = false;
        uiScript.ToggleInteract();
        uiScript.ToggleGameUI();

    }

    public void StartMiniGame(int gameNum)
    {
        gameCamera = cameraList[gameNum + 1];
        Debug.Log("Starting " + gameNames[gameNum]);
        gameCamera.SetActive(true);
        playerRender.enabled = false;
        IsPlayingGame = true;
        currentGame = gameNum;
        TriggerUI(gameNum);

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(255, 0, 0);
        Gizmos.DrawWireSphere(dartsAimPoint.transform.position, .2f);

    }

    private void TriggerUI(int gameNum)
    {
        uiScript.ToggleInteract();
        uiScript.ToggleGameUI();
        uiScript.ActiveGameSliders = uiScript.gameSliders[gameNum];
        uiScript.ToggleSlider(uiScript.ActiveGameSliders[0]);
    }



}
