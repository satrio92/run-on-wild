using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject itemTooltip;
    //[SerializeField] private TextMeshProUGUI itemTooltip;


    private void Awake()
    {
        itemTooltip.gameObject.SetActive(false);

    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ShowTooltip(string interactPrompt)
    {
        //itemTooltip.text = interactPrompt;
        itemTooltip.gameObject.SetActive(true);
    }

    public void HideTooltip()
    {
        itemTooltip.gameObject.SetActive(false);
    }

    public void UpdateTooltip()
    {

    }

    public void ShowReadable()
    {

    }

    private void CloseReadable()
    {

    }
}
