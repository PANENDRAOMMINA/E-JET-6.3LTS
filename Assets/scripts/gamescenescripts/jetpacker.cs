using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class jetpacker : MonoBehaviour
{
    // ----- States -----
    private enum State { Grounded, Thrusting, Falling }
    private State state = State.Falling;

    // ----- Same fields as before -----
    private Rigidbody2D rb;
    public bool ispushed = false;
    public Transform freepos;
    public float checkRadius;
    public LayerMask whatisground;
    public GameObject burst;
    [SerializeField] private float jumpforce;
    public Image fill;

    public static jetpacker instance;

    private InputAction thrust;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        fill = GameObject.Find("loadingfill").GetComponent<Image>();
        if (instance == null) instance = this;

        thrust = new InputAction("Thrust", InputActionType.Button, "<Pointer>/press");
    }

    private void Start()
    {
        audiomanager.instance.play("bg sound");
    }

    void OnEnable() => thrust.Enable();
    void OnDisable() => thrust.Disable();

    // ----- Decide the state (every frame) -----
    void Update()
    {
        bool grounded = Physics2D.OverlapCircle(freepos.position, checkRadius, whatisground);
        bool wantsThrust = thrust.IsPressed() && fill.fillAmount > 0;

        switch (state)
        {
            case State.Grounded:
                loadingbar.instance.increasefuel();
                if (wantsThrust)
                    ChangeState(State.Thrusting);
                break;

            case State.Thrusting:
                loadingbar.instance.decreasefuel();
                if (!wantsThrust)
                    ChangeState(grounded ? State.Grounded : State.Falling);
                break;

            case State.Falling:
                if (grounded)
                    ChangeState(State.Grounded);
                else if (wantsThrust)
                    ChangeState(State.Thrusting);
                break;
        }
    }

    // ----- One place where every state change happens -----
    void ChangeState(State next)
    {
        Debug.Log($"Jetpack: {state} -> {next}");
        state = next;
        burst.SetActive(state == State.Thrusting);   // enter action
    }

    // ----- Physics on the fixed clock (Lesson 1) -----
    void FixedUpdate()
    {
        rb.linearVelocity = (state == State.Thrusting ? Vector2.up : Vector2.down) * jumpforce;

        if (ispushed)
            rb.AddForce(new Vector2(-3f, 0f), ForceMode2D.Impulse);
    }
}
