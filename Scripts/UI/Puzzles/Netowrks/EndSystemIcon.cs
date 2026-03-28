using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class EndSystemIcon : NetworkIcon
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Sprite onIcon;
    [SerializeField] Sprite offIcon;
    [SerializeField] bool isHackable = true;
    [SerializeField] bool isOn = true;

    IHackable hackable;
    int cityNum;
    int facilityNum;
    int roomNum;
    int endSysNum;
    private void Start()
    {
        DisplayIcon();
    }

    /// <summary>
    /// call to set the IP Address for this EndSystem.
    /// </summary>
    /// <param name="cityNum"></param>
    /// <param name="facilityNum"></param>
    /// <param name="roomNum"></param>
    /// <param name="endSysNum"></param>
    public void SetIpAddress(int cityNum, int facilityNum, int roomNum, int endSysNum)
    {
        this.cityNum = cityNum;
        this.facilityNum = facilityNum;
        this.roomNum = roomNum;
        this.endSysNum = endSysNum;
        text.text = cityNum + "." + facilityNum + "." + roomNum + "." + endSysNum;
    }

    public string GetIPAddress()
    {
        return cityNum + "." + facilityNum + "." + roomNum + "." + endSysNum;
    }

    public void SetHackable(IHackable hackable)
    {
        this.hackable = hackable;
    }

    public int GetRoomNum()
    {
        return roomNum;
    }

    public int GetEndSysNum()
    {
        return endSysNum;
    }

    public void UpdateState()
    {
        if (!isHackable)
            return;

        isOn = !isOn;
        DisplayIcon();
        hackable.ChangeState();
    }

    public Sprite GetCurrentIcon()
    {
        if (isOn)
            return onIcon;
        else
            return offIcon;
    }

    public bool IsHackable()
    {
        return isHackable;
    }

    public bool IsTerminal()
    {
        return hackable == null;
    }

    private void DisplayIcon()
    {
        if (isOn)
            image.sprite = onIcon;
        else
            image.sprite = offIcon;
    }
}
