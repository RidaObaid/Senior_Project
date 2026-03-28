using System;
using UnityEngine;

public class NetworkSignal : MonoBehaviour
{ 
    [SerializeField] float travelSpeed;

    RouterPortWindow routerPortWindow;
    NetworkIcon iconCurrentlyOn;
    NetworkIcon iconToGo;
    EndSystemIcon terminalIcon;
    NetworkForwarding forwarding;
    float counter;
    bool isFrozen;
    public void SetTerminal(EndSystemIcon terminal)
    {
        terminalIcon = terminal;
        iconCurrentlyOn = terminal;
    }

    public void SetRouterPortWindow(RouterPortWindow routerPortWindow)
    {
        this.routerPortWindow = routerPortWindow;
    }

    public void SetFreeze(bool isFeeze)
    {
        isFrozen = isFeeze;
    }

    public void ResetSignal()
    {
        iconCurrentlyOn = terminalIcon;
        GetComponent<RectTransform>().anchoredPosition = iconCurrentlyOn.GetComponent<RectTransform>().anchoredPosition;
    }

    public NetworkIcon GetCurrentlyOn()
    {
        return iconCurrentlyOn;
    }

    public void SetIconToGo(NetworkIcon toGo)
    {
        iconToGo = toGo;
    }

    public NetworkIcon GetIconToGo()
    {
        return iconToGo;
    }

    private void Update()
    {
        if(iconToGo)
        {
            counter += Time.deltaTime;
            counter = Mathf.Clamp(counter, 0, 1);
            Vector2 prevPos = iconCurrentlyOn.GetComponent<RectTransform>().anchoredPosition;
            Vector2 nextPos = iconToGo.GetComponent<RectTransform>().anchoredPosition;
            Vector2 betweenPos = Vector2.Lerp( prevPos, nextPos, counter);
            GetComponent<RectTransform>().anchoredPosition = betweenPos;
            //Debug.Log("Counter: " + counter + ", currentlyOn: " + iconCurrentlyOn.name +" Pos: " + prevPos + ", toGo: " + iconToGo.name + " Pos: " + nextPos + ", Lerp: " + betweenPos);
            if (counter >= 1)
            {
                iconCurrentlyOn = iconToGo;
                iconToGo = null;
                counter = 0;
                if(iconCurrentlyOn is RouterIcon currentRouter)
                {
                    //Open Router Window
                    routerPortWindow.gameObject.SetActive(true);
                    routerPortWindow.PopulateWindow(this, currentRouter);
                }
                else
                {
                    forwarding.MoveSignal();
                }
            }
        }
        else if (iconCurrentlyOn as RouterIcon)
        {
            // Do Nothing and wait for player input
        }
        else if(!isFrozen)
        {
            forwarding.OpenWindow();
        }
        // Signal is frozen do nothing
    }

    internal void SetNetowrkForwarding(NetworkForwarding networkingForwarding)
    {
        forwarding = networkingForwarding;
    }
}
