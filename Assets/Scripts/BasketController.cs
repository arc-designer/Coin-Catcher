using UnityEngine;

public class BasketController : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] float keyboardSpeed = 10f;   
    [SerializeField] float xClamp = 7.5f;         

    float fixedY;

    void Start()
    {
        if (!cam) cam = Camera.main;
        fixedY = transform.position.y;
    }

    void Update()
    {
        
        if (GameManager.I != null && GameManager.I.IsGameOver()) return;

       
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(t.position.x, t.position.y, -cam.transform.position.z));
            transform.position = new Vector3(Mathf.Clamp(w.x, -xClamp, xClamp), fixedY, 0f);
            return;
        }

        
        float h = Input.GetAxisRaw("Horizontal");

        
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))  h = -1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) h =  1f;

        if (Mathf.Abs(h) > 0.01f)
        {
            float x = transform.position.x + h * keyboardSpeed * Time.deltaTime;
            transform.position = new Vector3(Mathf.Clamp(x, -xClamp, xClamp), fixedY, 0f);
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -cam.transform.position.z));
            transform.position = new Vector3(Mathf.Clamp(w.x, -xClamp, xClamp), fixedY, 0f);
        }
    }
}
