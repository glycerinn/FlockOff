using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed;
    public float destroyX;
    
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x <= destroyX)
        {
            Destroy(gameObject);
        }
    }
}
