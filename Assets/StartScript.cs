using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    private float timer = 3f;
    [SerializeField] private TextMeshProUGUI startText;
    private bool countdown = false;
    

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            countdown = true;
        }
    }

    private void Update()
    {
        if (countdown)
        {
            timer -= Time.deltaTime;
            timer = Mathf.FloorToInt(timer);
            startText.text = timer.ToString();
        }

        if (timer <= 0)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}