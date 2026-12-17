using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();

        player.takeDamage(damage);
        Destroy(gameObject);
    }
}
