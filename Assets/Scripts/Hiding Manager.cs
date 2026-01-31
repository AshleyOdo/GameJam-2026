using UnityEngine;

public class HidingManager : MonoBehaviour
{
    public GameObject hidingPlace; 
    public Transform player;

    void Start()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("HI");

        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("BYE");
        }
    }
}
