using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.EventSystems;

public class NetowrkUIMover : MonoBehaviour
{
    [SerializeField] InputActionAsset actions;
    [SerializeField] EventSystem eventSystem;
    static List<Transform> networkElements;
    static Vector2 oldMousePos;
    static float lmb; //LeftMouseButton
    static bool isMoveElements;
    private void Awake()
    {
        isMoveElements = true;
        networkElements = new List<Transform>();
        actions.FindActionMap("Inf_Th_Fac").FindAction("MoveNetworkUI").performed += MoveNetworkUI;
        actions.FindActionMap("Inf_Th_Fac").FindAction("MoveNetworkUI").canceled += MoveNetworkUI;
        actions.FindActionMap("Inf_Th_Fac").FindAction("MoveNetworkUI").Enable();
    }

    private void Update()
    {
        if(networkElements.Count == 0)
        {
            GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("NetworkElement");
            SetupList(gameObjects);
        }
        if(lmb > 0)
        {
            Vector2 movement = Mouse.current.position.ReadValue() - oldMousePos;
            networkElements.ForEach((element) => {
                Debug.Log("Moved element: " + element.name);
                element.GetComponent<RectTransform>().anchoredPosition += movement; 
            });
        }
        oldMousePos = Mouse.current.position.ReadValue();
    }

    public static void SetIsElementsMove(bool moveElements)
    {
        isMoveElements = moveElements;
    }

    private void MoveNetworkUI(InputAction.CallbackContext obj)
    {
        if(isMoveElements)
            lmb = obj.ReadValue<float>();
    }

    private static void SetupList(GameObject[] elements)
    {
        foreach (GameObject element in elements)
        {
            networkElements.Add(element.transform);
        }
    }
}
