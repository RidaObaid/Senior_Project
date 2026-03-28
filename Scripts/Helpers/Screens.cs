using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Screens : MonoBehaviour
{
    [SerializeField] Canvas screensCanvas;
    [SerializeField] Button camButtonPrefab;
    [SerializeField] string camsNaming = "CCTV_";

    SecurityCamera[] cameras;
    Button[] camButs;
    MainCamera mainCam;
    bool isPopulated;

    void Start()
    {
        mainCam = Camera.main.GetComponent<MainCamera>();
        cameras = FindObjectsByType<SecurityCamera>(FindObjectsSortMode.InstanceID);
        isPopulated = false;
        screensCanvas.gameObject.SetActive(false);
        camButs = new Button[cameras.Length];
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            screensCanvas.gameObject.SetActive(false);
            StopViewingCamera();
        }
    }

    public void ChangeCanvasState()
    {
        if (!isPopulated)
        {
            PopulateCanvas();
        }
        screensCanvas.gameObject.SetActive(!screensCanvas.gameObject.activeSelf);
        if (!screensCanvas.gameObject.activeSelf)
            StopViewingCamera();
        else
            RefreshButtons();
    }

    public void ViewCamera(int camNo)
    {
        //show the room that cameras[camNo] is inside
        Debug.Log("Viewing camera: " + cameras[camNo].name);
        if (cameras[camNo].IsShutDown())
            return;
        Vector2 camPos = new Vector2(cameras[camNo].transform.position.x, cameras[camNo].transform.position.y);
        mainCam.WatchCamView(camPos);
    }
    
    public void StopViewingCamera()
    {
        mainCam.ReturnToPlayer();
    }

    private void RefreshButtons()
    {
        for(int i = 0; i < camButs.Length; i++)
        {
            camButs[i].interactable = !cameras[i].IsShutDown();
        }
    }

    private void PopulateCanvas()
    {
        for (int i = 0; i < cameras.Length; i++)
        {
            Button camButInstance = Instantiate(camButtonPrefab, screensCanvas.transform);
            camButInstance.GetComponentInChildren<TextMeshProUGUI>().text = camsNaming + (i+1);
            int currentCamIndex = i;
            camButInstance.onClick.AddListener(() => {
                ViewCamera(currentCamIndex); 
            });
            camButs[i] = camButInstance;
        }
        isPopulated = true;
    }
}
