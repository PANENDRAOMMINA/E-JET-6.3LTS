using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class jetpacker : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D rb;
    private bool isgrounded;
    public bool ispushed=false;
    public Transform freepos;
    public float checkRadius;
    public LayerMask whatisground;


    // New input system 
    [SerializeField] private InputActionReference Thrust;
    private InputAction thrust;


    public GameObject burst;
    [SerializeField]
    private float jumpforce;
    private ParticleSystem particles;


    public Image fill;

    public static jetpacker instance;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); 
        particles = GetComponent<ParticleSystem>();
        fill = GameObject.Find("loadingfill").GetComponent<Image>();

        thrust = new InputAction("Thrust", InputActionType.Button, "<Pointer>/press");



        //Singleton pattern 
        if (instance == null)
        {
            instance = this;
        }

    }

    void OnEnable() => thrust.Enable();
    void OnDisable() => thrust.Disable();

    void Start()
    {
        audiomanager.instance.play("bg sound");
        Application.targetFrameRate = 30;
    }

    // Update is called once per frame
    void Update()
    {
        isgrounded = Physics2D.OverlapCircle(freepos.position, checkRadius, whatisground);
        
        
        if(isgrounded==true&& thrust.WasPressedThisFrame())
        {
            rb.linearVelocity = Vector2.up*jumpforce;
            burst.SetActive(true);
            loadingbar.instance.decreasefuel();
        }
        else if (isgrounded==true)
        {
            loadingbar.instance.increasefuel();
        }
        if(thrust.IsPressed()&&fill.fillAmount>0)
        {
            rb.linearVelocity = Vector2.up * jumpforce;
            burst.SetActive(true);
            loadingbar.instance.decreasefuel();
        }
        else
        {
            burst.SetActive(false);
            rb.linearVelocity = -Vector2.up * jumpforce;
           
        }

        if(ispushed)
        {
            rb.AddForce(new Vector2(-3f,0f),ForceMode2D.Impulse);
        }

       
    }
    
}
