using UnityEngine;

public class Player : MonoBehaviour
{
    public int maxHealth = 3;
    public int health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
    }

    public void takeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Max(health, 0);

        if(health <= 0)
        {
            Debug.Log("dead");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
