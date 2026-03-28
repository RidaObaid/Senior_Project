using UnityEngine;
using UnityEngine.UI;

public class SwitchIcon : NetworkIcon
{
    [SerializeField] Image image;
    [SerializeField] Sprite icon;
    [SerializeField] Image connector;
    [Tooltip("The angle between connectors")]
    [SerializeField] float angleJump = 15f;
    [SerializeField] float connectorWidth = 240.2f;
    [SerializeField] float connectorHeight = 9;

    //This variable is for converting from degree to radiant
    const float CONVERTER = Mathf.PI / 180f;
    EndSystemIcon[] endSystems;
    int roomNum;

    void Start()
    {
        image.sprite = icon;
    }

    public void SetRoomNum(int roomNum)
    {
        this.roomNum = roomNum;
    }

    public void SetEndSystems(EndSystemIcon[] endSystems)
    {
        this.endSystems = endSystems;
    }

    public EndSystemIcon[] GetEndSystems()
    {
        return endSystems;
    }

    public int GetEndSystemsCount()
    {
        return endSystems.Length;
    }

    public int GetRoomNum()
    {
        return roomNum;
    }

    public string GetIPAddress()
    {
        return endSystems[0].GetIPAddress();
    }

    public void PaintLines(int direction)
    {
        Debug.Log("Switch direction: " + direction);
        //direction = direction % 360; //To ensure it stays inside the 360 degrees
        for (int i = 0; i < endSystems.Length; i++)
        {
            float angle = angleJump * i + direction;
            float yPos = Mathf.Sin(angle * CONVERTER) * connectorWidth + transform.position.y;
            float xPos = Mathf.Cos(angle * CONVERTER) * connectorWidth + transform.position.x;
            endSystems[i].transform.position = new Vector2(xPos, yPos);
            Vector2 connectorPos = Vector2.Lerp(transform.position,
                endSystems[i].transform.position,
                0.5f);
            Image connectorInstance = Instantiate(connector, connectorPos, Quaternion.Euler(0, 0, angle), transform.parent);
            connectorInstance.rectTransform.sizeDelta = new Vector2(connectorWidth, connectorHeight);
            connectorInstance.name = "SwitchConnector_" + i;
        }
    }
}
