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

    private int timeLimit = 10;
    private float timer;



    private List<String> code = new List<String> { };
    private List<String> message = new List<string> { };

    [SerializeField] MorseCodeDictionary morseCodeDictionary;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        timer = 0;
       
    }

    // Update is called once per frame
    void Update()
    {

        var gamepad = DualSenseGamepad.GetBySlotIndex(0);
        pad = gamepad;
        gamepad.SetVibrationMode(VibrationMode.AdvancedAndCompatible);
        //gamepad.SetLightBarColor(Color.red);
       
        timer -= Time.deltaTime;
        Mathf.FloorToInt(timer);
        messageText.text = timer.ToString();

       


        var effect = new UnityEngine.InputSystem.PS5.TriggerEffectParam(UnityEngine.InputSystem.PS5.TriggerEffectMask.L2 | UnityEngine.InputSystem.PS5.TriggerEffectMask.R2);

        effect.right.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Weapon;
        effect.right.weapon.startPosition = 2;
        effect.right.weapon.endPosition = 3;
        effect.right.weapon.strength = 7;

     

        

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

    private void EndGame()
    {
      timer = Time.time;
        if(timer >= timeLimit)
        {
            SceneManager.LoadScene("EndScene");
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        //gameObject.SetActive(false);
        pad.SetLightBarColor(Color.white);
       // pad.SetMotorSpeeds(1f, 2f);

        vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;

        //panStereo will effect the motor left (-1f) or right (1f) that will play the audio effect
        //0 will play on both motors equally
        vibrationSource.panStereo = 1f;

        vibrationSource.PlayOnGamepad(pad.slotIndex);


       // wordText.text = String.Join("", code);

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
            pad.SetLightBarColor(Color.white);
            code.Add("-");
            codeText.text = string.Join("", code);
            StartCoroutine(Dash());
        }
    }

    public void OnLeftTrigger(InputAction.CallbackContext context)
    {
           
        if (context.performed)
        {
            pad.SetLightBarColor(Color.white);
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
       

        pad.SetMotorSpeeds(0f, 1f);
        pad.SetLightBarColor(Color.aquamarine);

        vibrationAudioDash.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        vibrationAudioDash.panStereo = 1f;
        vibrationAudioDash.PlayOnGamepad(pad.slotIndex);

        gameObject.GetComponent<Renderer>().material.color = Color.aquamarine;


        yield return new WaitForSeconds(.5f);
        pad.SetMotorSpeeds(0f, 0f);
        yield return new WaitForSeconds(10f);
    }


    IEnumerator Dot()
    {
      

        pad.SetMotorSpeeds(1f, 0f);
      

        vibrationAudioDot.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Speaker;
        vibrationAudioDot.panStereo = -1f;
        vibrationAudioDot.PlayOnGamepad(pad.slotIndex);

        gameObject.GetComponent<Renderer>().material.color = Color.blue;


        pad.SetLightBarColor(Color.blue);

        yield return new WaitForSeconds(.1f);
        pad.SetMotorSpeeds(0f, 0f);
        yield return new WaitForSeconds(10f);

    }



    IEnumerator PlayCode()
    {
        code.Clear();
        message.Clear();
        //message.Add(".");
        //message.Add("-");

        var randomLetter = morseCodeDictionary.translation.Keys.ToArray()[(int)Random.Range(0, morseCodeDictionary.translation.Keys.Count - 1)];
        var randomCode = morseCodeDictionary.translation[randomLetter];
        message.Add(randomCode.ToString());

        foreach ( char value in randomCode)
        {
            Debug.Log("CHar: "+ value);
            if(value == '.')
            {
                StartCoroutine(Dot());
                StartCoroutine((Waiting()));
                Debug.Log("Dot");
                yield return new WaitForSeconds(.2f);
            }
            if(value == '-')
            {
                StartCoroutine(Dash());
                StartCoroutine((Waiting()));

                Debug.Log("Dash");

                yield return new WaitForSeconds(.2f);
            }
            else
            {
                Debug.Log("Broke");
            }
        }
        //pad.SetMotorSpeeds(9f, 10f);
        //yield return new WaitForSeconds(.2f);
        //pad.SetMotorSpeeds(0f, 0f);
        //yield return new WaitForSeconds(.5f);
        //pad.SetMotorSpeeds(1f, 2f);
        //yield return new WaitForSeconds(.8f);
        //pad.SetMotorSpeeds(0f, 0f);

       // messageText.text = String.Join(" ", message);

    }

    IEnumerator Waiting()
    {
        Debug.Log("Waiting");
        yield return new WaitForSeconds(200f);
        Debug.Log("//////");

    }
    









}
