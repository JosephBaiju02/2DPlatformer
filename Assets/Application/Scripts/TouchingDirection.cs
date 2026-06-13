using UnityEngine;

public class TouchingDirection : MonoBehaviour
{
    Rigidbody2D rb;
    CapsuleCollider2D touchingCol;

    public ContactFilter2D castFilter;
    public float groundDistance = 0.5f;

    Animator animator;
      
    RaycastHit2D[] groundHits = new RaycastHit2D[5];

    public bool IsGrounded
    {
        get { return _isGrounded; }
        private set { _isGrounded = value;
        animator.SetBool(AnimationStrings.isGrounded,value)}

    }



    private bool _isGrounded;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingCol = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        IsGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistance) > 0;
    }
}
