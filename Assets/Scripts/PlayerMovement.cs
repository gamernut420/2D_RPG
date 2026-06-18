using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public int facingDirection = 1; // 1 for right, -1 for left
    public float playerHalfWidth;
    public float playerHalfHeight;
    private Camera mainCamera;
    private Vector2 screenBounds;
    private Rigidbody2D rb;
    public Animator anim;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
        
        
    }

    void FixedUpdate()
    {
        //Vector3 viewPos = transform.position;
        //viewPos.x = Mathf.Clamp(viewPos.x, screenBounds.x * -1 + playerHalfWidth, screenBounds.x - playerHalfWidth);
        //viewPos.y = Mathf.Clamp(viewPos.y, screenBounds.y * -1 + playerHalfHeight, screenBounds.y - playerHalfHeight);
        //transform.position = viewPos;
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        if (horizontal != 0)
        {
            facingDirection = horizontal > 0 ? 1 : -1;
            transform.localScale = new Vector3(facingDirection, 1, 1);
            //mainCamera.transform.lossyScale = new Vector3(1,1,1);
        }

        anim.SetFloat("Horizontal", Mathf.Abs(horizontal));
        anim.SetFloat("Vertical", Mathf.Abs(vertical));

        rb.linearVelocity = new Vector2(horizontal, vertical) * moveSpeed;
    
    }
}
