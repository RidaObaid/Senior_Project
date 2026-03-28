using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class RouterPortWindow : MonoBehaviour
{
    [SerializeField] NetworkForwarding networkForwarding;
    [SerializeField] Button routerButtonPrefab;
    [SerializeField] Transform content;
    [SerializeField] Transform window;

    List<EndSystemIcon> allSubnets;

    public void SetAllSubnets(List<EndSystemIcon> allSubnets)
    {
        this.allSubnets = allSubnets;
    }

    public void PopulateWindow(NetworkSignal signal, RouterIcon currentRouter)
    {
        //Remove previous buttons
        for (int i = 1; i < content.childCount; i++)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        window.gameObject.SetActive(true);

        List<EndSystemIcon> subnets = CloneSubnetsList();

        while (subnets.Count > 0)
        {
            NetworkIcon networkNode = NetworkPathFinder.CreatePath(currentRouter, subnets[0]);
            int portNum = currentRouter.GetPortByNetworkIcon(networkNode);
            SetupButton(networkNode, signal, portNum, subnets[0].GetIPAddress());
            subnets.RemoveAt(0);
        }
    }

    public void CloseWindow()
    {
        window.gameObject.SetActive(false);
    }

    private List<EndSystemIcon> CloneSubnetsList()
    {
        List<EndSystemIcon> clone = new List<EndSystemIcon>();
        allSubnets.ForEach((endSystem) => { clone.Add(endSystem); });
        return clone;
    }

    private void SetupButton(NetworkIcon networkNode, NetworkSignal signal, int portNum, string ipAddress)
    {
        ipAddress = ipAddress.Remove(ipAddress.Length - 1);
        Button buttonInstance = Instantiate(routerButtonPrefab, content);
        buttonInstance.GetComponentInChildren<TextMeshProUGUI>().text = ipAddress + "0  \t" + portNum;
        //Program the button to 1) Move Signal 2) close window
        buttonInstance.onClick.AddListener(() => {
            networkForwarding.MoveSignal(networkNode, ipAddress);
            NetowrkUIMover.SetIsElementsMove(true);
            CloseWindow();
        });
    }
}
