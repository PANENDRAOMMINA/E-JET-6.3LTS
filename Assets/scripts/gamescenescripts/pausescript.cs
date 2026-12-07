using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class pausescript : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject pause;
    public bool ispaused;
    public static pausescript instance;
    public Animator anim;


    private InputAction back;


    void OnEnable()
    {
        back.Enable();
        // start listening to GameEvents.PlayerCrashed
        GameEvents.PlayerCrashed += PlayerCrashed;
    }

    void OnDisable()
    {
        back.Disable();
        // stop listening
        GameEvents.PlayerCrashed -= PlayerCrashed;
    }

    // when the player crashes:
    //   stop allowing pause
    public void PlayerCrashed()
    {
        ispaused = false;
    }

    public void Awake()
    {
        ispaused = true;
        if(instance==null)
        {
            instance = this;
        }

        back = new InputAction("Back", InputActionType.Button, "<keyboard>/Escape");


    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(back.WasPressedThisFrame()&&ispaused)
        {
            //admanager.instance.showinterstitialad();
            Time.timeScale = 0f;
            pause.SetActive(true);
            anim.SetBool("ispaused", true);
           
        }
    }
    public void resume()
    {
        
        pause.SetActive(false);
        Time.timeScale = 1f;
        audiomanager.instance.play("click");
    }
    public void menu()
    {
        audiomanager.instance.play("click");
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }


}
