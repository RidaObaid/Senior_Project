using UnityEngine;

public class SecurityCamera : MonoBehaviour, ISeeker, IHackable
{
    [Range(0f, 360f)][Tooltip("At which point it stops and turns the opposite direction")]
    [SerializeField] float turnAngle = 60;
    [Tooltip("The speed of the securityCamera rotation")]
    [SerializeField] float rotationSpeed = 2f;
    [Tooltip("The object that sees the player")]
    [SerializeField] GameObject seekShape;
    [Tooltip("SpriteRenderer of the red box ontop of the camera")]
    [SerializeField] SpriteRenderer indicator;
    [Tooltip("Color of the indicator when the camera is on")]
    [SerializeField] Color onColor = Color.red;
    [Tooltip("Color of the indicator when the camera is off")]
    [SerializeField] Color offColor = Color.gray;

    private Collider2D seekCollider;
    private bool isShutDown;
    private float angleOrigin;
    private Collider2D playerCollider;
    private float swingTimer;

    void Start()
    {
        //Use this method to setup variables
        angleOrigin = transform.rotation.eulerAngles.z;
        swingTimer = 0;
        seekCollider = seekShape.GetComponent<Collider2D>();
        playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();
    }

    void Update()
    {
        //If camera is shutdown return immediately
        if (isShutDown)
            return;
        //Move Camera sight using Seek()
        Seek();
        //If player is in range call WatchingPlayer()
        if (seekCollider.IsTouching(playerCollider))
        {
            WatchingPlayer(playerCollider.GetComponent<Detection>());
        }
    }

    public bool IsShutDown()
    {
        return isShutDown;
    }

    public void Seek()
    {   //Using Mathf.Clamp to keep the camera rotating between the desired range
        swingTimer += Time.deltaTime;
        float angle = Mathf.Sin(swingTimer * rotationSpeed) * turnAngle + angleOrigin;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void ChangeState()
    {
        //This method is responsible for switching the camera on and off
        isShutDown = !isShutDown;
        seekShape.SetActive(!isShutDown);
        if(isShutDown)
        {
            indicator.color = offColor;
        }
        else
        {
            indicator.color = onColor;
        }
    }

    public void WatchingPlayer(Detection player)
    {
        //Increases player's detectionLevel
        Debug.Log(player.name + " is being watched by " + name);
        player.BeingWatched();
    }
}
