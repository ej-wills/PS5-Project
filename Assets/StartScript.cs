using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartScript : MonoBehaviour
{
    private float timer = 3f;
    [SerializeField] private TextMeshProUGUI startText;
    private bool countdown = false;
    private bool isCOunting = false;
    

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            countdown = true;
        }
    }

    private void Update()
    {
        if (countdown && !isCOunting)
        {
           
            StartCoroutine(Countdown());
            isCOunting = true;
        }

        if (timer <= 0)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }


    private IEnumerator Countdown()
    {
        while (timer > 0)
        {
            timer -= 1f;
            startText.text = Mathf.FloorToInt(timer).ToString();
         
            yield return new WaitForSeconds(1f);
        }
        startText.text = "0";
    }
}