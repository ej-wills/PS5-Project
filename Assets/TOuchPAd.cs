using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;


using UnityEngine.InputSystem.PS5;
using UnityEngine.UI;
using System.Linq;
using Random = UnityEngine.Random;

public class TOuchPAd : MonoBehaviour
{
    [SerializeField] private float speed;
    DualSenseGamepad pad;
    [SerializeField] private AudioSource vibrationSource;
    [SerializeField] private AudioSource vibrationAudioDash;
    [SerializeField] private AudioSource vibrationAudioDot;
    


    [SerializeField] private TextMeshProUGUI codeText;
    [SerializeField] private TextMeshProUGUI wordText;
    [SerializeField] private TextMeshProUGUI messageText;

   
    private float gameTimer = 30;
    private bool isPlaying = false;
    private bool isCounting = false;



    private List<String> code = new List<String> { };
    private List<String> message = new List<string> { };
    public static List<String> word = new List<string> { };

    [SerializeField] MorseCodeDictionary morseCodeDictionary;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        gameTimer = 30;
       
    }
    private void Start()
    {
        isPlaying = true;
    }
    // Update is called once per frame
    void Update()
    {

        var gamepad = DualSenseGamepad.GetBySlotIndex(0);
        pad = gamepad;
        gamepad.SetVibrationMode(VibrationMode.AdvancedAndCompatible);
        

       


        var effect = new UnityEngine.InputSystem.PS5.TriggerEffectParam(UnityEngine.InputSystem.PS5.TriggerEffectMask.L2 | UnityEngine.InputSystem.PS5.TriggerEffectMask.R2);

        effect.right.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Weapon;
        effect.right.weapon.startPosition = 2;
        effect.right.weapon.endPosition = 3;
        effect.right.weapon.strength = 7;

     
        if(isPlaying && !isCounting)
        {
            StartCoroutine(Coundown());
        }
        

        if(morseCodeDictionary == null)
        {
            Debug.Log("Broken");
        }
        foreach(var value in morseCodeDictionary.translation)
        {
           

            if(value.Value == string.Join("", code))
            {
                Debug.Log("KEYCODE: " + value.Key);
                break;
            }
        }


        gamepad.SetTriggerEffect(effect);

        EndGame();

    }

    private IEnumerator Coundown()
    {

        gameTimer -= Time.deltaTime;
        messageText.text = Mathf.FloorToInt(gameTimer).ToString();
        yield return new WaitForSeconds(1f);
    }

    private void EndGame()
    {
     
        if(gameTimer <= 0)
        {
            SceneManager.LoadScene("EndScene");
            pad.SetMotorSpeeds(0f, 0f);
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        
        pad.SetLightBarColor(Color.white);
       

        vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;

     
        vibrationSource.panStereo = 1f;

        vibrationSource.PlayOnGamepad(pad.slotIndex);


       

        foreach (var value in morseCodeDictionary.translation)
        {
           
            if(string.Join("", code) == value.Value)
            {
                if (string.Join("", message) == string.Join("", code))
                {
                    Debug.Log("WOrds: " + string.Join("", code) + "  " + value.Value);

                    wordText.text = value.Key;

                    pad.SetLightBarColor(Color.green);
                    break;
              }
            else
            {
                pad.SetLightBarColor(Color.red);
                Debug.Log("Wrong Value");
            }
            }
        }    
    }

    public void OnRightTrigger(InputAction.CallbackContext context)
    {
        if (context.performed)
        { 
            
            code.Add("-");
            codeText.text = string.Join("", code);
            StartCoroutine(Dash());
        }
    }

    public void OnLeftTrigger(InputAction.CallbackContext context)
    {
           
        if (context.performed)
        {
         
            code.Add(".");
            codeText.text = string.Join("", code);

            StartCoroutine(Dot());
        }
 
        

    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            StartCoroutine(PlayCode());
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Debug.Log("Triangle");
        if(context.started)
        {
            code.Clear();
            codeText.text = String.Join(" ", code);
        }
    }




    IEnumerator Dash()
    {
       
        yield return new WaitForSeconds(.1f);

        pad.SetMotorSpeeds(0f, 10f);
        pad.SetLightBarColor(Color.purple);
        yield return new WaitForSeconds(.1f);

        vibrationAudioDash.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        vibrationAudioDash.panStereo = 1f;
        vibrationAudioDash.PlayOnGamepad(pad.slotIndex);

        gameObject.GetComponent<Renderer>().material.color = Color.purple;


        yield return new WaitForSeconds(.8f);
        pad.SetMotorSpeeds(0f, 0f);
  
        
    }


    IEnumerator Dot()
    {
      
        yield return new WaitForSeconds(.1f);

        pad.SetMotorSpeeds(1f, 0f);
        pad.SetLightBarColor(Color.blue);
      
        yield return new WaitForSeconds(.1f);

        vibrationAudioDot.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        vibrationAudioDot.panStereo = -1f;
        vibrationAudioDot.PlayOnGamepad(pad.slotIndex);
        gameObject.GetComponent<Renderer>().material.color = Color.blue;




        yield return new WaitForSeconds(.4f);
        pad.SetMotorSpeeds(0f, 0f);
      

    }



    IEnumerator PlayCode()
    {
        code.Clear();
        message.Clear();


        var randomLetter = morseCodeDictionary.translation.Keys.ToArray()[(int)Random.Range(0, morseCodeDictionary.translation.Keys.Count - 1)];
        var randomCode = morseCodeDictionary.translation[randomLetter];
        message.Add(randomCode.ToString());
        word.Add(randomLetter);


        foreach ( char value in randomCode)
        {
            Debug.Log("CHar: "+ value);
            if(value == '.')
            {
                StartCoroutine(Dot());
              
               
                Debug.Log("Dot");
                yield return new WaitForSeconds(.4f);
            }
            if(value == '-')
            {
                StartCoroutine(Dash());
               
               
                Debug.Log("Dash");

                yield return new WaitForSeconds(.4f);
            }
            else
            {
                Debug.Log("Broke");
            }

            Debug.Log(string.Join("", word));
        }
     

    }

   

   
    









}
