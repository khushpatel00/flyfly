using UnityEngine;

public class CameraFollowScript : MonoBehaviour
{
    public GameObject player;
    //private Vector3 offset = new Vector3(10, 1, -30)s;
    private Vector3 cameraPosition = new Vector3(0, 0, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //private int playerX = player.transform.position.x
        cameraPosition.Set(player.transform.position.x, player.transform.position.y + 1, player.transform.position.z-30);
        transform.position = cameraPosition;
        //Debug.Log(player.transform.position.x);
        //transform.position = Vector3(player.transform.position.x + 10, 1, -30);
    }
}
