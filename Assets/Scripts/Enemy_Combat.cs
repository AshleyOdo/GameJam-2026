using UnityEngine;

public class Enemy_Combat : MonoBehaviour
{
    public int danger = 1;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerDanger>().ChangeDangerLevel(-danger);
        }
    }
}