using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


using UnityEngine.InputSystem.PS5;
using UnityEngine.UI;

public class TOuchPAd : MonoBehaviour
{
    [SerializeField] private float speed;
    DualSenseGamepad pad;
    [SerializeField] private AudioSource vibrationSource;
    [SerializeField] private TextMeshProUGUI codeText;
    [SerializeField] private TextMeshProUGUI wordText;
    [SerializeField] private TextMeshProUGUI messageText;



    private List<String> code = new List<String> { };
    private List<String> message = new List<string> { };

    MorseCodeDictionary morseCodeDictionary;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
       
        code.Add(".");
        code.Add("-");
    }

    // Update is called once per frame
    void Update()
    {

        var gamepad = DualSenseGamepad.GetBySlotIndex(0);
        pad = gamepad;
        gamepad.SetVibrationMode(VibrationMode.AdvancedAndCompatible);
        gamepad.SetLightBarColor(Color.red);
       


       


        var effect = new UnityEngine.InputSystem.PS5.TriggerEffectParam(UnityEngine.InputSystem.PS5.TriggerEffectMask.L2 | UnityEngine.InputSystem.PS5.TriggerEffectMask.R2);

        effect.right.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Weapon;
        effect.right.weapon.startPosition = 2;
        effect.right.weapon.endPosition = 3;
        effect.right.weapon.strength = 7;

        //effect.left.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Vibration;
        //effect.left.vibration.position = 2;
        //effect.left.vibration.amplitude = 7;
        //effect.left.vibration.frequency = 55;

        Debug.Log("code:" + string.Join("", code));

        if(morseCodeDictionary == null)
        {
            Debug.Log("Broken");
        }
        foreach(var value in morseCodeDictionary.translation)
        {
            Debug.Log("Dictionary:" +  value.Value);

            if(value.Value == string.Join("", code))
            {
                Debug.Log("KEYCODE: " + value.Key);
                break;
            }
        }


        gamepad.SetTriggerEffect(effect);

    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        //gameObject.SetActive(false);
        pad.SetLightBarColor(Color.white);
       // pad.SetMotorSpeeds(1f, 2f);

        vibrationSource.gamepadSpeakerOutputType = GamepadSpeakerOutputType.Vibration;

        //panStereo will effect the motor left (-1f) or right (1f) that will play the audio effect
        //0 will play on both motors equally
        vibrationSource.panStereo = 0f;

        vibrationSource.PlayOnGamepad(pad.slotIndex);


        wordText.text = String.Join("", code);
        
        

       

    }

    public void OnRightTrigger(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //gameObject.SetActive(false);
            pad.SetLightBarColor(Color.white);
            StartCoroutine(Dash());
        }
    }

    public void OnLeftTrigger(InputAction.CallbackContext context)
    {
           
        if (context.performed)
        {
            pad.SetLightBarColor(Color.white);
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
        if(context.performed)
        {
            code.Clear();
            wordText.text = String.Join(" ", code);
        }
    }




    IEnumerator Dash()
    {
        pad.SetMotorSpeeds(250f, 256f);
        code.Add("-");
        codeText.text = "-";

        yield return new WaitForSeconds(.6f);
        pad.SetMotorSpeeds(0f, 0f);
    }


    IEnumerator Dot()
    {
        pad.SetMotorSpeeds(9f, 10f);
        code.Add(".");
        codeText.text = ".";

        pad.SetLightBarColor(Color.blue);

        yield return new WaitForSeconds(.2f);
        pad.SetMotorSpeeds(0f, 0f);
    }



    IEnumerator PlayCode()
    {
        message.Clear();
        message.Add(".");
        message.Add("-");

        pad.SetMotorSpeeds(9f, 10f);
        yield return new WaitForSeconds(.2f);
        pad.SetMotorSpeeds(0f, 0f);
        yield return new WaitForSeconds(.5f);
        pad.SetMotorSpeeds(1f, 2f);
        yield return new WaitForSeconds(.8f);
        pad.SetMotorSpeeds(0f, 0f);

        messageText.text = String.Join(" ", message);

    }

    









}
