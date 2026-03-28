using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PopupWindow : MonoBehaviour
{
    [SerializeField] Transform background;
    [SerializeField] Button changeStateButtonPrefab;
    [SerializeField] Image iconImage;
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] string labelText = "Change state of:\n";
    public void OpenWindow(EndSystemIcon endSystem)
    {
        if (endSystem.IsTerminal()) //Terminal
        {
            gameObject.SetActive(false);
            return;
        }
        Button changeStateButton = Instantiate(changeStateButtonPrefab, background);
        changeStateButton.onClick.AddListener(() => { 
            endSystem.UpdateState(); 
            gameObject.SetActive(false);
        });
        iconImage.sprite = endSystem.GetCurrentIcon();
        label.text = labelText + endSystem.name;
    }

}
