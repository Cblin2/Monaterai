using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody playerRb;
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 directionF = new Vector3(h, 0f, v);

    }

   
}