using System.Collections.Generic;
using UnityEngine;

public class NetworkPathFinder : MonoBehaviour
{
    static RouterIcon[] routers;

    public static void SetRouters(RouterIcon[] routers)
    {
        NetworkPathFinder.routers = routers;
    }
    /// <summary>
    /// This method is used to create a path from the router to the first endsystem in a subnet. It returns the first node the router travels too.
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <returns></returns>
    public static NetworkIcon CreatePath(RouterIcon start, EndSystemIcon end)
    {
        List<NetworkIcon> path = new List<NetworkIcon>();
        path.Add(start);

        if (start == end)
        {
            Debug.LogWarning("Router that has a port directed towards itself?! Quite Unheard of! Might I add quite downright diabolical even!");
            return null;
        }
        // Means that the endSystem is connected to this very router
        RouterIcon endRouter = FindCorrectRouter(end.GetRoomNum());
        if(start == endRouter)
        {
            SwitchIcon switchIcon = FindCorrectSwitch(start, end.GetRoomNum());
            //Return the switch
            if (switchIcon != null)
                return switchIcon;
            else
                return end;
        }
        // Means that the current router is connected to the endSystem's router
        if (IsConnected(start, endRouter))
        {
            return endRouter;
        }
        RouterIcon sharedRouter = IsConnectedBySharedRouter(start, endRouter);
        if (sharedRouter != null)
        {
            return sharedRouter;
        }
        AddRoutersToPath(path, start, endRouter);
        return path[1];
    }

    /// <summary>
    /// This method is to create the shortest path from one EndSystem to another EndSystem
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <returns></returns>
    public static List<NetworkIcon> CreatePath(EndSystemIcon start, EndSystemIcon end)
    {
        List<NetworkIcon> path = new List<NetworkIcon>();
        path.Add(start);

        if (start == end)
        {
            Debug.LogWarning("Player should not be able to select the endSystem he is currently at!");
            return null;
        }
        //Check if they are in the same room
        if (start.GetRoomNum() == end.GetRoomNum())
        {
            //If they're in the same room they must be connected by a switch
            SwitchIcon switchIcon = FindCorrectSwitch(FindCorrectRouter(start.GetRoomNum()), start.GetRoomNum());
            if (switchIcon == null)
            {
                Debug.LogError("Serious error! Two endSystems have the same Room Number yet not connected by a Switch!");
            }
            path.Add(switchIcon);
            path.Add(end);
        }
        else
        {
            RouterIcon router = FindCorrectRouter(start.GetRoomNum());
            SwitchIcon switchIcon = FindCorrectSwitch(router, start.GetRoomNum());
            if (switchIcon != null)
            {
                path.Add(switchIcon);
            }
            path.Add(router);
            //If they are not connected to the same router then add routers
            RouterIcon endRouter = FindCorrectRouter(end.GetRoomNum());
            if (router != endRouter)
            {
                AddRoutersToPath(path, router, endRouter);
            }
            SwitchIcon EndswitchIcon = FindCorrectSwitch(endRouter, end.GetRoomNum());
            if (EndswitchIcon != null)
            {
                path.Add(EndswitchIcon);
            }
            path.Add(end);
        }
        return path;
    }

    private static void AddRoutersToPath(List<NetworkIcon> path, RouterIcon startRouter, RouterIcon endRouter)
    {
        int counter = 0;
        while (startRouter != null && startRouter != endRouter)
        {
            if (counter > 30)
            {
                break;
            }
            //Check if routers are connected
            if (IsConnected(startRouter, endRouter))
            {
                path.Add(endRouter);
                startRouter = endRouter;
                continue;
            }
            //Check if they have a shared router
            RouterIcon sharedRouter = IsConnectedBySharedRouter(startRouter, endRouter);
            if (sharedRouter != null)
            {
                path.Add(sharedRouter);
                path.Add(endRouter);
                startRouter = endRouter;
            }
            else // Will only enter here, when the router count is 6, 7, or 8
            {
                Vector2Int startRouterPos = GetRouterPos(startRouter.GetRouterPos());
                Vector2Int endRouterPos = GetRouterPos(endRouter.GetRouterPos());
                //If Start vertically in mid Go Right if on leftside, and go Left if on rightside
                if (startRouterPos.y == 0)
                {
                    if (startRouterPos.x == 1)
                    {
                        startRouter = (RouterIcon)startRouter.GetNetworkIconByPort(4);
                    }
                    else
                    {
                        startRouter = (RouterIcon)startRouter.GetNetworkIconByPort(0);
                    }
                }
                //If Start not vertically in mid, then go mid (If not possbile) Check Horizontal
                else if (startRouter.GetNetworkIconByPort(2) is RouterIcon up && up != null)// 2 always means the up port
                {
                    startRouter = up;
                }
                else if (startRouter.GetNetworkIconByPort(6) is RouterIcon down && down != null)// 6 always means the down port
                {
                    startRouter = down;
                }
                //Check Horizontal: Move Start to same horizontal aspect of End
                else if (endRouterPos.x == -1)
                {
                    startRouter = (RouterIcon)startRouter.GetNetworkIconByPort(4);// 4 always mean the left port
                }
                else //Check Horizontal: Else End is in mid or in the right, then go Right
                {
                    startRouter = (RouterIcon)startRouter.GetNetworkIconByPort(0);
                }
                path.Add(startRouter);
            }
            counter++;
        }
    }

    private static Vector2Int GetRouterPos(int pos)
    {
        //Leave it 0 if it is in the middle
        Vector2Int accuratePos = Vector2Int.zero;
        if (pos > 4)//Top
        {
            accuratePos.y = 1;
        }
        else if (pos < 4 && pos != 0)//Bot
        {
            accuratePos.y = -1;
        }
        if (pos > 6 || pos < 2)//Right
        {
            accuratePos.x = 1;
        }
        else if (pos > 2 && pos < 6)//Left
        {
            accuratePos.x = -1;
        }

        return accuratePos;
    }

    private static bool IsConnected(RouterIcon searchIn, RouterIcon searchFor)
    {
        for (int i = 0; i < RouterIcon.GetTotalPortNum(); i++)
        {
            NetworkIcon networkObject = searchIn.GetNetworkIconByPort(i);
            if (networkObject as RouterIcon && networkObject == searchFor)
                return true;
        }
        return false;
    }

    private static RouterIcon IsConnectedBySharedRouter(RouterIcon startRouter, RouterIcon endRouter)
    {
        Debug.Log("Start: " + startRouter.name + ", End: " + endRouter.name);
        //Search for Router in startRouter
        for (int i = 0; i < RouterIcon.GetTotalPortNum(); i++)
        {
            if (!(startRouter.GetNetworkIconByPort(i) is RouterIcon startShared))
                continue;
            Debug.Log("Start router in portNum: " + i + ", Found Router: " + startShared);
            //Search for Router in endRouter, then check if it is the same router that startRouter has.
            for (int j = 0; j < RouterIcon.GetTotalPortNum(); j++)
            {
                if (!(endRouter.GetNetworkIconByPort(j) is RouterIcon endShared))
                    continue;
                Debug.Log("End router in portNum: " + j + ", Found Router: " + endShared);
                if (startShared == endShared)
                {
                    return startShared;
                }
            }
        }
        Debug.Log("There is no shared router between: " + startRouter.name + " & " + endRouter.name);
        return null;
    }

    private static RouterIcon FindCorrectRouter(int roomNum)
    {
        foreach (RouterIcon router in routers)
        {
            for (int i = 0; i < RouterIcon.GetTotalPortNum(); i++)
            {
                if (router.GetNetworkIconByPort(i) as SwitchIcon)
                {
                    SwitchIcon switchIcon = (SwitchIcon)router.GetNetworkIconByPort(i);
                    if (switchIcon.GetRoomNum() == roomNum)
                        return router;
                }
                else if (router.GetNetworkIconByPort(i) as EndSystemIcon)
                {
                    EndSystemIcon endSystem = (EndSystemIcon)router.GetNetworkIconByPort(i);
                    if (endSystem.GetRoomNum() == roomNum)
                        return router;
                }
            }
        }
        return null;
    }

    private static SwitchIcon FindCorrectSwitch(RouterIcon router, int roomNum)
    {
        for (int i = 0; i < RouterIcon.GetTotalPortNum(); i++)
        {
            if (router.GetNetworkIconByPort(i) as SwitchIcon)
            {
                SwitchIcon switchIcon = (SwitchIcon)router.GetNetworkIconByPort(i);
                Debug.Log("Found a switch in router: " + router.name + ", the switch is in Subnet: " + switchIcon.GetRoomNum() + ", the subnet we are looking for is: " + roomNum);
                if (switchIcon.GetRoomNum() == roomNum)
                    return switchIcon;
            }
        }
        //Meaning that the endsystem is connected directly to the router
        return null;
    }
}

