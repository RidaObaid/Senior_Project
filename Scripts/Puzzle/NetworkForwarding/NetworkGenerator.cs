using System.Collections.Generic;
using UnityEngine;

public class NetworkGenerator : MonoBehaviour
{
    [Header("Network Building Blocks")]
    [SerializeField] EndSystemIcon securityCam;
    [SerializeField] string cameraName = "Camera_";
    [SerializeField] EndSystemIcon door;
    [SerializeField] string doorName = "Door_";
    [SerializeField] EndSystemIcon heavyDoor;
    [SerializeField] string heavyDoorName = "Secure_Door";
    [SerializeField] RouterIcon routerIcon;
    [Range(1, 8)]
    [SerializeField] int routerCount;
    [SerializeField] EndSystemIcon terminalIcon;
    [SerializeField] string terminalName = "Terminal";
    [Header("IP Address")]
    [Tooltip("The first digit in the IP Address (Should be the same for levels in the same section)")]
    [SerializeField] int cityNum;
    [Tooltip("The second digit in the IP Address (Should be different between levels)")]
    [SerializeField] int facilityNum;

    bool isCanvasPainted = false;
    RouterIcon[] routers;
    List<EndSystemIcon> allSubnets;
    private void Start()
    {
        allSubnets = new List<EndSystemIcon>();
        routers = new RouterIcon[routerCount];
        for (int i = 0; i < routerCount; i++)
        {   //                      0      4    2    6       1        5          7         3
            // Positioning will be Right, Left, Up, Down, RightUp, LeftDown, RightDown, LeftUp
            routers[i] = Instantiate(routerIcon, transform);
            routers[i].SetRouterPos(RouterIcon.routerPorts[i], !(routerCount > 1));
            routers[i].SetRouterName("Router_" + i);
            Debug.Log("Router #" + i + " has the name: " + routers[i].name);
        }
        if (routerCount > 1)
            NeighboringRouters(routerCount);
    }

    //Recursive method
    private void NeighboringRouters(int connection)
    {
        //                                      (4)                         (3)                   (2)               (1)
        // Connecting(NoCorners) will be Down with Right and Left. Up with Right and Left. Left with Right. Right will be alone
        //                                       (8)                            (7)                     (6)                             (5)  
        // Connecting(WithCorners) will be LeftUp with Left and Up. RightDown with Right and Down. LeftDown with Left and Down. RightUp with Right and Up.
        switch (connection)
        {
            case 2:
                //Left with Right. No Recall
                routers[connection - 1].AddRouterToPort(0, routers[0]);
                break;
            case 3:
                //Up with Right and Left. Recall(2)
                routers[connection - 1].AddRouterToPort(7, routers[0]);
                routers[connection - 1].AddRouterToPort(5, routers[1]);
                NeighboringRouters(2);
                break;
            case -3:
                //Up with Right and Left. No Recall
                connection *= -1;
                routers[connection - 1].AddRouterToPort(7, routers[0]);
                routers[connection - 1].AddRouterToPort(5, routers[1]);
                break;
            case 4:
                //Down with Right and Left. Recall(-3)
                routers[connection - 1].AddRouterToPort(1, routers[0]);
                routers[connection - 1].AddRouterToPort(3, routers[1]);
                NeighboringRouters(-3);
                break;
            case 5:
                //RightUp with Right and Up. Recall(4)
                routers[connection - 1].AddRouterToPort(6, routers[0]);
                routers[connection - 1].AddRouterToPort(4, routers[2]);
                NeighboringRouters(4);
                break;
            case -5:
                //RightUp with Right and Up. Recall(2)
                connection *= -1;
                routers[connection - 1].AddRouterToPort(6, routers[0]);
                routers[connection - 1].AddRouterToPort(4, routers[2]);
                NeighboringRouters(2);
                break;
            case 6:
                //LeftDown with Left and Down. Recall(-5)
                routers[connection - 1].AddRouterToPort(2, routers[1]);
                routers[connection - 1].AddRouterToPort(0, routers[3]);
                NeighboringRouters(-5);
                break;
            case 7:
                //RightDown with Right and Down. Recall(6)
                routers[connection - 1].AddRouterToPort(2, routers[0]);
                routers[connection - 1].AddRouterToPort(4, routers[3]);
                NeighboringRouters(6);
                break;
            case 8:
                //LeftUp with Left and Up. Recall(7)
                routers[connection - 1].AddRouterToPort(6, routers[1]);
                routers[connection - 1].AddRouterToPort(0, routers[2]);
                NeighboringRouters(7);
                break;
            default:
                Debug.LogWarning("Connection: " + connection + "isn't there how did you get this number?");
                break;
        }
    }

    public List<EndSystemIcon> GetAllSubnets()
    {
        return allSubnets;
    }

    public bool IsCanvasPainted()
    {
        return isCanvasPainted;
    }

    public RouterIcon[] PaintCanvas(Terminal terminal, NetworkSignal signalPrefab, out NetworkSignal signal)
    {
        List<EndSystemIcon> endSystems = new List<EndSystemIcon>();
        int roomCounter = 1;
        int routerCounter = 0, camCounter = 1, doorCounter = 1;
        EndSystemIcon termIcon = null;
        foreach (Room room in terminal.GetRooms())
        {
            int roomNum = RoomNumGenerator(roomCounter);
            int endSystemNum = 2;
            bool isSubnetAdded = false;
            endSystems.Clear();
            // This method checks if the terminal is in the room. If yes it instantiates it and increments the endSystemNum.
            if (termIcon == null)
                endSystemNum = IsTerminalInRoom(terminal, endSystems, room, roomNum, endSystemNum, out termIcon);
            foreach (IHackable hackable in room.GetTermInters())
            {
                EndSystemIcon endSystemIcon;
                if (hackable as SecurityCamera) 
                {
                    endSystemIcon = Instantiate(securityCam, transform);
                    endSystemIcon.name = cameraName + camCounter;
                    camCounter++;
                }
                else if (hackable as Door)
                {
                    endSystemIcon = Instantiate(door, transform);
                    endSystemIcon.name = doorName + doorCounter;
                    doorCounter++;
                }
                else
                {
                    endSystemIcon = Instantiate(heavyDoor, transform);
                    endSystemIcon.name = heavyDoorName;
                }
                if(!isSubnetAdded)
                {
                    allSubnets.Add(endSystemIcon);
                    isSubnetAdded = true;
                }
                endSystemIcon.SetHackable(hackable);
                endSystemIcon.SetIpAddress(cityNum, facilityNum, roomNum, endSystemNum);
                endSystemNum++;
                endSystems.Add(endSystemIcon);
            }
            if (endSystems.Count == 0) // There is no hackable object in a room 
                continue;
            if (routerCounter < routerCount)
            {
                if (endSystems.Count > 1)
                    PopulateRouter(endSystems.ToArray(), routers[routerCounter++], roomNum);
                else
                    PopulateRouter(endSystems[0], routers[routerCounter++]);
            }
            else
            {
                // Find the least occupied router and add the endsystem or switch to it
                int suitableRouter = FindSuitableRouter();
                Debug.Log("freePort: " + suitableRouter);
                if (endSystems.Count > 1)
                    PopulateRouter(endSystems.ToArray(), routers[suitableRouter], roomNum);
                else
                    PopulateRouter(endSystems[0], routers[suitableRouter]);
            }
            roomCounter++;
        }
        ConnectRouters();
        isCanvasPainted = true;
        if(termIcon == null)
        {
            Debug.LogWarning("This is a serious error. The terminal room was not found!");
        }
        signal = CreateNetworkSignal(termIcon, signalPrefab);
        return routers;
    }

    private NetworkSignal CreateNetworkSignal(EndSystemIcon termIcon, NetworkSignal signal)
    {
        NetworkSignal signalInstance = Instantiate(signal, termIcon.transform.position, Quaternion.identity, transform);
        signalInstance.SetTerminal(termIcon);
        return signalInstance;
    }

    private int FindSuitableRouter()
    {
        int routerIndex = 0;
        for (int i = 1; i < routers.Length; i++)
        {
            if (routers[i].GetTotalUsedPorts() < routers[routerIndex].GetTotalUsedPorts())
            {
                routerIndex = i;
            }
        }
        return routerIndex;
    }

    private void PopulateRouter(EndSystemIcon[] endSystems, RouterIcon router, int roomNum)
    {
        router.PaintSwitch(endSystems, roomNum);
    }

    private void PopulateRouter(EndSystemIcon endSystem, RouterIcon router)
    {
        router.AddEndSystem(endSystem);
    }

    private void ConnectRouters()
    {
        foreach (RouterIcon router in routers)
        {
            router.PaintLines();
        }
    }

    private int IsTerminalInRoom(Terminal terminal, List<EndSystemIcon> endSystems, Room room, int roomNum, int endSystemNum, out EndSystemIcon terminalInstance)
    {
        terminalInstance = null;
        if (room == terminal.GetTerminalRoom())
        {
            terminalInstance = Instantiate(terminalIcon, transform);
            terminalInstance.SetIpAddress(cityNum, facilityNum, roomNum, endSystemNum);
            terminalInstance.name = terminalName;
            endSystemNum++;
            endSystems.Add(terminalInstance);
        }
        Debug.Log("Currently at room: " + room.name + ", and the state of terminal is: " + terminalInstance);
        return endSystemNum;
    }

    private int RoomNumGenerator(int subnetNum)
    {
        //Must be between 0 and 20
        int roomNum = Random.Range(0, 20);
        roomNum = roomNum * 10 + subnetNum;
        return roomNum;
    }
}
