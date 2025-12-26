using UnityEngine;

public class PlayerControlScript : MonoBehaviour
{
    private int forwardSpeed = 75;
    private int leanSpeed = 50;
    private int leanInput = 0;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        leanInput = (int)Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * Time.deltaTime * forwardSpeed);

        if (leanInput == 1) rb.AddForce(1 * Time.deltaTime * leanSpeed, 0f, 0f);
        if (leanInput == 0)
        {
            transform.Rotate(Vector3.right * Time.deltaTime * leanSpeed);
            transform.Translate(Vector3.down * Time.deltaTime * forwardSpeed);
        }
        else transform.Rotate(Vector3.right * Time.deltaTime * leanSpeed * leanInput);
    }
}
