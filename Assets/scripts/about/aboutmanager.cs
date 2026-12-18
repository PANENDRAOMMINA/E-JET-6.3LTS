using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class aboutmanager : MonoBehaviour
{


    private InputAction back;


    private void Awake()
    {
        back = new InputAction("Back", InputActionType.Button, "<keyboard>/Escape");
    }

    void OnEnable()
    {
        // switch the back action on
        back.Enable();
    }

    void OnDisable()
    {
        back.Disable();
        // switch the back action off
    }



    // Update is called once per frame
    void Update()
    {
        if(back.WasPressedThisFrame())
        {
            SceneManager.LoadScene(0);
        }
    }
}
