using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class EndScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI endText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        endText.text = string.Join("", TOuchPAd.word);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
