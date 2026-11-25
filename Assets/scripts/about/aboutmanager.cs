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

    // Start is called before the first frame update
    void Start()
    {
        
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
