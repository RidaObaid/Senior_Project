using UnityEngine;

public class MainCamera : MonoBehaviour
{
    PlayerController player;
    float zPos;
    bool isFollow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        zPos = transform.position.z;
        // bool to know if the camera should follow player movement
        isFollow = true;
    }

    void Update()
    {
        if(isFollow)
        {
            transform.position = new Vector3(player.transform.position.x, player.transform.position.y, zPos);
        }
    }

    public void WatchCamView(Vector2 camPos)
    {
        isFollow = false;
        Vector3 newPos = new Vector3(camPos.x, camPos.y, zPos);
        transform.position = newPos;
    }

    public void ReturnToPlayer()
    {
        isFollow = true;
    }
}
