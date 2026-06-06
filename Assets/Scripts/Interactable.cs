using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject gameManager;
    private GameManager gmScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager");
        gmScript = gameManager.GetComponent<GameManager>();
    }
    void OnTriggerEnter(Collider other)
    {
        gmScript.NearestInteractable = this.gameObject.transform.parent.parent.gameObject;
    }
    void OnTriggerExit(Collider other)
    {
        gmScript.NearestInteractable = null;
    }
}
