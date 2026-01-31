using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public GameObject maskCanvas; 
    public Transform player;

    void Start()
    {
        maskCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("HI");
            maskCanvas.SetActive(true); 
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            maskCanvas.SetActive(false);
        }
    }

    
}
