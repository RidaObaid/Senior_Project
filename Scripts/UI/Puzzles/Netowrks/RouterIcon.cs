using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class RouterIcon : NetworkIcon
{

    public static readonly int[] routerPorts = { 0, 4, 2, 6, 1, 5, 7, 3 };

    enum PortExits {Right, RightUp, Up, LeftUp, Left, LeftDown, Down, RightDown };
    [SerializeField] Image image;
    [SerializeField] Sprite icon;
    [SerializeField] Image connector;
    [Tooltip("The angle between connectors")]
    [SerializeField] float angleJump = 15f;
    [SerializeField] float connectorWidth = 240f;
    [SerializeField] float connectorHeight = 9f;
    [SerializeField] SwitchIcon switchPrefab;

    // Number of port exits equals to 8, because there is only 8 directions
    const int PORT_NUM = 8;
    //Converts degree to radian
    const float RADIAN_CONVERTER = Mathf.PI / 180f;
    //Converts radian to degree
    const float DEGREE_CONVERTER = 180f / MathF.PI;
    //Converts the direction to an angle
    const int DIRECTION_CONVERTER = 45;
    PortExits routerPos;
    PortExits oppositePos;
    bool isAlone;
    NetworkIcon[] ports;
    void Awake()
    {
        image.sprite = icon;
        ports = new NetworkIcon[PORT_NUM];
    }

    public static int GetTotalPortNum()
    {
        return PORT_NUM;
    }

    public static int[] GetRouterNumberingPorts()
    {
        return routerPorts;
    }

    /// <summary>
    /// This returns the NetworkIcon that is connected to this router. It takes in an int which is the int index.
    /// </summary>
    /// <param name="portNum"></param>
    /// <returns></returns>
    public NetworkIcon GetNetworkIconByPort(int portNum)
    {
        return ports[portNum];
    }

    public int GetPortByNetworkIcon(NetworkIcon networkIcon)
    {
        for (int i = 0; i < PORT_NUM; i++)
        {
            if(ports[i] == networkIcon)
            {
                return i;
            }
        }
        return -1;
    }

    public int GetRouterPos()
    {
        return (int)routerPos;
    }

    public void SetRouterPos(int pos, bool isAlone)
    {
        this.isAlone = isAlone;
        routerPos = (PortExits)pos;
        if(!isAlone)
        {
            Vector2 newPosition = Vector2.zero;
            if (routerPos == PortExits.Up || routerPos == PortExits.LeftUp || routerPos == PortExits.RightUp)
                newPosition.y += connectorWidth;
            else if (routerPos == PortExits.Down || routerPos == PortExits.LeftDown || routerPos == PortExits.RightDown)
                    newPosition.y -= connectorWidth;
            if (routerPos == PortExits.Right || routerPos == PortExits.RightDown || routerPos == PortExits.RightUp)
                newPosition.x += connectorWidth;
            else if (routerPos == PortExits.Left || routerPos == PortExits.LeftDown || routerPos == PortExits.LeftUp)
                newPosition.x -= connectorWidth;
            image.rectTransform.anchoredPosition = newPosition;
            oppositePos = GetOppositePort(pos);
        }
    }

    public void SetRouterName(string routerName)
    {
        name = routerName;
    }

    public int GetTotalUsedPorts()
    {
        int usedPorts = 0;
        foreach(NetworkIcon port in ports)
        {
            if (port != null)
                usedPorts++;
        }
        return usedPorts;
    }

    public void AddEndSystem(EndSystemIcon endSystem)
    {
        int nextFreePort = GetNextFreePort();
        if (nextFreePort < 0)
        {
            Debug.LogError("This router is full why is it being called?");
            return;
        }
        AddToPort(endSystem, nextFreePort);
    }

    public void AddRouterToPort(int portExit, RouterIcon routerToAdd)
    {
        Debug.Log("(FirstPhase)This Router: " + name + ", Other Router: " + routerToAdd.name + "port: " + (PortExits)portExit + " is being occupied.");
        ports[portExit] = routerToAdd;
        PortExits oppositeExit = GetOppositePort(portExit);
        routerToAdd.AddRouterToPort(oppositeExit, this);
    }

    private PortExits GetOppositePort(int port)
    {
        PortExits oppositePort = PortExits.Left;
        switch ((PortExits)port)
        {
            case PortExits.Down:
                oppositePort = PortExits.Up;
                break;
            case PortExits.Left:
                oppositePort = PortExits.Right;
                break;
            case PortExits.Up:
                oppositePort = PortExits.Down;
                break;
            case PortExits.Right:
                oppositePort = PortExits.Left;
                break;
            case PortExits.LeftDown:
                oppositePort = PortExits.RightUp;
                break;
            case PortExits.LeftUp:
                oppositePort = PortExits.RightDown;
                break;
            case PortExits.RightDown:
                oppositePort = PortExits.LeftUp;
                break;
            case PortExits.RightUp:
                oppositePort = PortExits.LeftDown;
                break;
        }
        return oppositePort;
    }

    void AddRouterToPort(PortExits port, RouterIcon routerToAdd)
    {
        Debug.Log("(SecondPhase) This Router: " + name + ", Other Router: " + routerToAdd.name + "port: " + port + " is being occupied.");
        ports[(int)port] = routerToAdd;
    }

    public void PaintSwitch(EndSystemIcon[] endSystems, int roomNum)
    {
        int nextFreePort = GetNextFreePort();
        if(nextFreePort < 0)
        {
            Debug.LogError("This router is full why is it being called?");
            return;
        }
        SwitchIcon switchInstance = Instantiate(switchPrefab, transform.parent);
        switchInstance.SetRoomNum(roomNum);
        switchInstance.SetEndSystems(endSystems);
        AddToPort(switchInstance, nextFreePort);
    }

    // Add connectors between and router and their switches and endsystems. Also positions them
    public void PaintLines()
    {
        for (int i = 0; i < ports.Length; i++)
        {
            if (ports[i] == null) continue;
            if (ports[i] as RouterIcon) continue;
            float angle = angleJump * i;
            float yPos = Mathf.Sin(angle * RADIAN_CONVERTER) * connectorWidth + transform.position.y;
            float xPos = Mathf.Cos(angle * RADIAN_CONVERTER) * connectorWidth + transform.position.x;
            ports[i].transform.position = new Vector2(xPos, yPos);
            Vector2 connectorPos = Vector2.Lerp(transform.position,
                ports[i].transform.position,
                0.5f);
            Image connectorInstance = Instantiate(connector, connectorPos, Quaternion.Euler(0, 0, angle), transform.parent);
            connectorInstance.rectTransform.sizeDelta = new Vector2(connectorWidth, connectorHeight);
            connectorInstance.name = "RouterToOtherConnector_" + i;
            if (ports[i] as SwitchIcon)
            {
                Debug.Log("Direction: " + (PortExits)i + ", port: " + ports[i].name);
                PaintSwitchLines((SwitchIcon)ports[i], i);
            }
        }
        Debug.Log("Router: " + name + " has " + GetTotalUsedPorts() + " ports used. Position of the router is: " + routerPos);
        PaintRouterLines();
    }

    //Tells the switch to position endSystems and to add connectors between switch and endSystems
    private void PaintSwitchLines(SwitchIcon switchIcon, int direction)
    {
        //This calculation is for getting the rotation the switch will put the endSystems in
        int leftMostAngle = GetLeftMostAngle(switchIcon, direction * DIRECTION_CONVERTER); 
        switchIcon.PaintLines(leftMostAngle); 
    }

    private int GetLeftMostAngle(SwitchIcon switchIcon, int direction)
    {
        //The direction is the middle angle subtract by half the amount of endsystems present
        int leftMostAngle = direction - DIRECTION_CONVERTER * (switchIcon.GetEndSystemsCount()/2);
        return leftMostAngle;
    }

    private void AddToPort(NetworkIcon connectedTo, int nextFreePort)
    {
        Debug.Log("The next free port nmber is: " + nextFreePort + 
            " which translates too: " + (PortExits)nextFreePort + 
            " this is for the NetworkIcon: " + connectedTo.name);
        ports[nextFreePort] = connectedTo;
    }

    private int GetNextFreePort()
    {
        if (GetTotalUsedPorts() == ports.Length)
            return -1; // fully occupied

        int start = (int)routerPos;

        // Step pattern: first self (0), then ±1, then ±2, etc.
        for (int offset = 0; offset < ports.Length; offset++)
        {
            int leftCheck = (start - offset + ports.Length) % ports.Length;
            int rightCheck = (start + offset) % ports.Length;

            // First check "right side" of offset (including offset 0 = self)
            if (ports[rightCheck] == null)
                return rightCheck;

            // Then check "left side" (but skip offset=0 because that was self already)
            if (offset != 0 && ports[leftCheck] == null)
                return leftCheck;
        }

        return -1; // fallback
    }

    //Adds connectors between routers
    private void PaintRouterLines()
    {
        for (int i = 0; i < ports.Length; i++)
        {
            if (ports[i] as RouterIcon)
            {

                float yPos = ports[i].GetComponent<RectTransform>().anchoredPosition.y - GetComponent<RectTransform>().anchoredPosition.y;
                float xPos = ports[i].GetComponent<RectTransform>().anchoredPosition.x - GetComponent<RectTransform>().anchoredPosition.x;
                float r = Mathf.Sqrt(Mathf.Pow(xPos, 2) + Mathf.Pow(yPos, 2));
                float radianAngle = Mathf.Atan(yPos / xPos);
                float angle = radianAngle * DEGREE_CONVERTER;
                Debug.Log("yPos: " + yPos + ", xPos: " + xPos + ", r: " + r + ", radianAngle: " + radianAngle + ", Angle: " + angle);
                Vector2 connectorPos = Vector2.Lerp(transform.position,
                    ports[i].transform.position,
                    0.5f);
                Image connectorInstance = Instantiate(connector, connectorPos, Quaternion.Euler(0, 0, angle), transform.parent);
                connectorInstance.rectTransform.sizeDelta = new Vector2(r, connectorHeight);
                connectorInstance.name = "RouterToRouterConnector_" + i;
            }
        }
    }
}
