using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndSystemWindow : MonoBehaviour
{
    [SerializeField] NetworkForwarding networkingRouting;
    [SerializeField] Button endSystemButtonPrefab;
    [SerializeField] Transform content;
    [SerializeField] Transform window;
    [SerializeField] TextMeshProUGUI selectedEndSystemText;

    string chosenSubnet;
    bool isWindowPopulated;

    public void PopulateWindow(RouterIcon[] routers, NetworkSignal signal)
    {
        foreach(RouterIcon router in routers)
        {
            Debug.Log("Router: " + router.name + " has " + router.GetTotalUsedPorts() + " ports used.");
            for (int i = 0; i < RouterIcon.GetTotalPortNum(); i++)
            {
                NetworkIcon networkObject = router.GetNetworkIconByPort(i);
                if (networkObject as EndSystemIcon)
                {
                    EndSystemIcon endSystem = (EndSystemIcon)networkObject;
                    SetupButton(endSystem, signal);
                }
                else if (networkObject as SwitchIcon)
                {
                    Debug.Log("Router: " + router.name + " has a switch attached to it.");
                    SwitchIcon switchIcon = (SwitchIcon)networkObject;
                    foreach (EndSystemIcon endSystem in switchIcon.GetEndSystems())
                    {
                        SetupButton(endSystem, signal);
                    }
                }
            }
        }
        isWindowPopulated = true;
        transform.SetSiblingIndex(transform.parent.hierarchyCount);
    }

    public bool IsWindowPopulated()
    {
        return isWindowPopulated;
    }

    public void OpenWindow()
    {
        window.gameObject.SetActive(true);
    }

    public string GetChosenSubnet()
    {
        Debug.Log("Chosen subnet: " + chosenSubnet);
        return chosenSubnet;
    }

    public void ResetSelectedEndSystem()
    {
        selectedEndSystemText.text = "";
        chosenSubnet = "";
    }

    public void CloseWindow()
    {
        window.gameObject.SetActive(false);
    }

    private void SetupButton(EndSystemIcon endSystem, NetworkSignal signal)
    {
        Button buttonInstance = Instantiate(endSystemButtonPrefab, content);
        //Get the label and ip address
        buttonInstance.GetComponentInChildren<TextMeshProUGUI>().text = endSystem.GetIPAddress() + "   " + endSystem.name;
        //Program the button to 1) Save desired endSystem 2) Move Signal to router or endSystem 3) close window
        buttonInstance.onClick.AddListener( () => {
            //Signal will always stop on an EndSystem
            networkingRouting.CreatePathing((EndSystemIcon)signal.GetCurrentlyOn(), endSystem);
            selectedEndSystemText.text = endSystem.name + ": " + endSystem.GetIPAddress();
            chosenSubnet = endSystem.GetIPAddress().Remove(endSystem.GetIPAddress().Length - 1);
            networkingRouting.MoveSignal();
            NetowrkUIMover.SetIsElementsMove(true);
            CloseWindow();
        });
    }
}
