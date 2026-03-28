using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class NetworkForwarding : Puzzle
{
    [Header("Penalty Factors")]
    [Tooltip("Termination Penalty Percentage")][Range(0f, 1f)]
    [SerializeField] float termPenPer = 0.15f;
    [Tooltip("Incorrect Port Exit Penalty Percentage")][Range(0f, 1f)]
    [SerializeField] float incrctPrtExtPenPer = 0.05f;
    [Header("Network UI elements")]
    [SerializeField] NetworkGenerator generator;
    [SerializeField] NetworkSignal signalPrefab;
    [SerializeField] EndSystemWindow endSystemWindow;
    [SerializeField] RouterPortWindow routerPortWindow;
    [SerializeField] TextMeshProUGUI errorText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float delayTimer = 1.5f;
    [SerializeField] PopupWindow popupWindow;
    [SerializeField] Canvas windowsCanvas;

    List<NetworkIcon> path;
    PlayerController player;
    NetworkSignal signal;
    RouterIcon[] routers;

    bool enteredRouterNetwork;
    bool startedPath;
    bool puzzleStarted;

    //Counts the number of times the player chose the wrong port exit
    int incorrectExitCount;
    //Counts the number of connection terminations
    int numberOfTerminations;
    //Counts the number of times the player got a timer penalty
    Vector3Int numOfTimerPenalties;
    //Keeps count of how many times player called hint
    int hintCounter;
    private void Start()
    {
        numOfTimerPenalties = Vector3Int.zero;
        puzzleStarted = false;
        errorText.enabled = false;
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        path = new List<NetworkIcon>();
        popupWindow.gameObject.SetActive(false);
    }

    private void Update()
    {
        if(puzzleStarted)
        {
            timer += Time.deltaTime;
            int minutes = (int)timer / 60;
            int seconds = (int)timer % 60;
            timerText.text = minutes + ":" + seconds;
        }   
    }

    public override void PlayPuzzle(PuzzleGiver puzzleGiver)
    {
        //Stop playerController
        player.gameObject.SetActive(false);
        windowsCanvas.enabled = true;
        if(!generator.IsCanvasPainted())
        {
            routers = generator.PaintCanvas((Terminal)puzzleGiver, signalPrefab, out signal);
            routerPortWindow.SetAllSubnets(generator.GetAllSubnets());
        }
            

        if(routers == null || signal == null)
        {
            Debug.LogError("routers or signal is null this is a serious problem! Routers: " + routers + ", Signal: " + signal);
            return;
        }
        if (!endSystemWindow.IsWindowPopulated())
        {
            enteredRouterNetwork = false;
            startedPath = false;
            signal.SetNetowrkForwarding(this);
            signal.SetRouterPortWindow(routerPortWindow);
            routerPortWindow.CloseWindow();
            endSystemWindow.PopulateWindow(routers, signal);
        } 
        else
        {
            StartCoroutine(RestartPuzzle(0));
        }
    }

    public void HintCallCounter()
    {
        hintCounter++;
    }

    protected override float HintPenalty()
    {
        return hintPenalty * hintCounter;
    }

    protected override float GetPenaltyPercentage()
    {
        float totalPenalty = 0;
        //Termination penalty
        totalPenalty += termPenPer * numberOfTerminations;
        Debug.Log("Termination Penalty: " + totalPenalty);
        //Wrong exit port penalty
        totalPenalty += incrctPrtExtPenPer * incorrectExitCount;
        Debug.Log("Incorrect Port Exit Penalty + Termination Penalty: " + totalPenalty);
        //Hint Penalty
        //totalPenalty = HintPenalty();

        //To ensure it doesn't get over 1 or under 0
        return Mathf.Clamp01(totalPenalty);
    }

    protected override float TimerPenalty()
    {
        Debug.Log("Timer: " + (int)timer);
        Debug.Log("Networks puzzle has no timer penalty!");
        return 0;
        if (timer <= timerIntervals.x)
        {
            //No penalties
            return 0;
        }
        else if (timer > timerIntervals.x && timer <= timerIntervals.y)
        {
            //Lowest penalties
            return timerPenalties.x;
        }
        else if (timer > timerIntervals.y && timer <= timerIntervals.z)
        {
            //Midium penalties
            return timerPenalties.y;
        }
        else
        {
            //Highest penalties
            return timerPenalties.z;
        }
    }

    public IEnumerator RestartPuzzle(float time)
    {
        yield return new WaitForSeconds(time);
        popupWindow.gameObject.SetActive(false);
        errorText.enabled = false;
        enteredRouterNetwork = false;
        endSystemWindow.ResetSelectedEndSystem();
        path.Clear();
        signal.ResetSignal();
        routerPortWindow.CloseWindow();
        endSystemWindow.OpenWindow();
        signal.SetFreeze(false);
    }

    public void ClosePuzzle()
    {
        level.SaveScore(id, GiveScore());
        puzzleStarted = false;
        timer = 0;
        windowsCanvas.enabled = false;
        errorText.enabled = false;
        player.gameObject.SetActive(true);
        path.Clear();
    }

    public void CreatePathing(EndSystemIcon start, EndSystemIcon end)
    {
        puzzleStarted = true;
        NetworkPathFinder.SetRouters(routers);
        path = NetworkPathFinder.CreatePath(start, end);
    }

    public void MoveSignal()
    {
        if(path.Count > 0)
        {
            startedPath = true;
            NetworkIcon nextNetworkNode = path[0];

            if(enteredRouterNetwork && !(signal.GetCurrentlyOn() as RouterIcon))
            {
                //puzzleStarted = false;
                // The start and end of the path will always be an EndSystem
                EndSystemIcon end = (EndSystemIcon)path[path.Count - 1];
                int roomNum = GetCurrentRoomNum(signal.GetCurrentlyOn());
               if (end.GetRoomNum() != roomNum)
               {
                    //Write logic to terminate connection & to restart the puzzle.
                    errorText.enabled = true;
                    numberOfTerminations++;
                    signal.SetFreeze(true);
                    StartCoroutine(RestartPuzzle(delayTimer));
                    return;
               }
            }
            path.RemoveAt(0);
            signal.SetIconToGo(nextNetworkNode);
        }
    }

    private int GetCurrentRoomNum(NetworkIcon networkIcon)
    {
        if(networkIcon is EndSystemIcon endSystem)
        {
            return endSystem.GetRoomNum();
        }
        else if (networkIcon is SwitchIcon switchIcon)
        {
            return switchIcon.GetRoomNum();
        }
        //Should be impossible to reach
        return -1;
    }

    public void MoveSignal(NetworkIcon networkIcon, string subnet)
    {
        enteredRouterNetwork = true;
        if(subnet != endSystemWindow.GetChosenSubnet())
        {
            incorrectExitCount++;
        }
        if(path[0] as RouterIcon)
            path.RemoveAt(0);
        signal.SetIconToGo(networkIcon);
    }

    public void OpenWindow()
    {
        //Reset timer because player finished 
        //puzzleStarted = false;
        if(startedPath)
        {
            OpenPopupWindow();
        }
        else if(!popupWindow.gameObject.activeSelf)
        {
            OpenEndSystemWindow();
        }
    }
    private void OpenEndSystemWindow()
    {
        puzzleStarted = true;
        endSystemWindow.OpenWindow();
    }
    private void OpenPopupWindow()
    {
        startedPath = false;
        enteredRouterNetwork = false;
        popupWindow.gameObject.SetActive(true);
        EndSystemIcon endSystem = (EndSystemIcon)signal.GetCurrentlyOn();
        popupWindow.OpenWindow(endSystem);
    }
}
