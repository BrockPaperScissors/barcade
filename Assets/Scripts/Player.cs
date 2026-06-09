using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotateSpeed = 50f;
    private Vector3 playerMovement;
    private float playerTurn;
    private Rigidbody rb;
    public GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameManager.IsPlayingGame)
        {
            if (Input.GetKey(KeyCode.W))
            {
                this.transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed);
            }
            if (Input.GetKey(KeyCode.S))
            {
                this.transform.Translate(Vector3.forward * -1 * Time.deltaTime * moveSpeed);
            }
            if (Input.GetKey(KeyCode.A))
            {
                this.transform.Rotate(Vector3.down, rotateSpeed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.D))
            {
                this.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
            }
            if (Input.GetKeyDown(KeyCode.F))
            {
                if (gameManager.NearestInteractable != null)
                {
                    switch (gameManager.NearestInteractable.name)
                    {
                        case ("Skeeball"):
                            if (gameManager.GameTokens > 0)
                            {
                                gameManager.StartMiniGame(0);
                                gameManager.GameTokens -= 1;
                            }
                            else
                            {
                                Debug.Log("Not enough tokens");
                            }
                            break;
                        case ("ATM"):
                            if (gameManager.GameTokens == 0)
                            {
                                Debug.Log("Granting tokens");
                                gameManager.GameTokens = 3;
                            }
                            else
                            {
                                Debug.Log("Spend your tokens first");
                            }
                            break;
                        case ("DartBoard"):
                            if (gameManager.GameTokens > 0)
                            {
                                gameManager.StartMiniGame(1);
                                gameManager.GameTokens -= 1;
                            }
                            else
                            {
                                Debug.Log("Not enough tokens");
                            }

                            break;


                        default:
                            break;

                    }
                }
            }
        }
        else if (gameManager.IsPlayingGame)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                gameManager.ExitGame();
            }
        }


    }

}
