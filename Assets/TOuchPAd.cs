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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
/*
        pad.SetLightBarColor(Color.red);
        pad.SetVibrationMode(VibrationMode.Compatible);*/
       /* pad = DualSenseGamepad.GetBySlotIndex(0);*/
        //Debug.Log(pad);

    }

    // Update is called once per frame
    void Update()
    {

        pad = DualSenseGamepad.GetBySlotIndex(0);
        pad.SetVibrationMode(VibrationMode.AdvancedAndCompatible);
        pad.SetLightBarColor(Color.red);
       


       


        var effect = new UnityEngine.InputSystem.PS5.TriggerEffectParam(UnityEngine.InputSystem.PS5.TriggerEffectMask.L2 | UnityEngine.InputSystem.PS5.TriggerEffectMask.R2);

        effect.right.mode = UnityEngine.InputSystem.PS5.TriggerEffectMode.Weapon;
        effect.right.weapon.startPosition = 3;
        effect.right.weapon.endPosition = 8;
        effect.right.weapon.strength = 8;

       

        pad.SetTriggerEffect(effect);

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

        //foreach (String s in code)
        //{
        //    wordText.text = s;
        // }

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
        pad.SetMotorSpeeds(1f, 1f);
        code.Add(" - ");
        codeText.text = " - ";

        yield return new WaitForSeconds(.8f);
        pad.SetMotorSpeeds(0f, 0f);
    }


    IEnumerator Dot()
    {
        pad.SetMotorSpeeds(9f, 10f);
        code.Add(" . ");
        codeText.text = " . ";


        yield return new WaitForSeconds(.2f);
        pad.SetMotorSpeeds(0f, 0f);
    }



    IEnumerator PlayCode()
    {
        message.Clear();
        message.Add(" . ");
        message.Add(" - ");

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
