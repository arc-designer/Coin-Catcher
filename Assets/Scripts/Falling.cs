using UnityEngine;

public class Falling : MonoBehaviour
{
    float speed;
    float killY;

    public void Init(float s, float kill)
    {
        speed = s;
        killY = kill;
    }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
        if (transform.position.y < killY) Destroy(gameObject);
    }
}
