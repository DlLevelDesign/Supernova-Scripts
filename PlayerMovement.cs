using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float maxSpeed = 10f;
    public float currentSpeed;
    public float startSpeed = 5f;
    public float minSpeed = 0f;
    public float regenRate = 1f;
    public float constantUpwardSpeed = 5f;

    [Header("Movement Mode")]
    public bool canMoveFreely = false; // Toggle free movement within camera bounds

    private Rigidbody2D rb;
    private Vector2 input;

    private Camera mainCam;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
        currentSpeed = startSpeed;
    }

    private void Update()
    {
        // Get input
        float x = Input.GetAxisRaw("Horizontal");
        float y = canMoveFreely ? Input.GetAxisRaw("Vertical") : 0f; // only if free movement is allowed
        input = new Vector2(x, y).normalized;

        // Regen speed
        currentSpeed = Mathf.Clamp(currentSpeed + regenRate * Time.deltaTime, minSpeed, maxSpeed);
    }

    private void FixedUpdate()
    {
        Vector2 velocity;

        if (canMoveFreely)
        {
            // Free movement in both X & Y, but always moving upward too
            velocity = new Vector2(input.x * currentSpeed, input.y * currentSpeed + constantUpwardSpeed);
        }
        else
        {
            // Normal mode: left/right only, always moving upward
            velocity = new Vector2(input.x * currentSpeed, constantUpwardSpeed);
        }

        rb.linearVelocity = velocity;

        // Clamp player inside camera view
        ClampToCamera();
    }

    private void ClampToCamera()
    {
        Vector3 pos = transform.position;

        // Convert viewport edges (0,0 bottom-left; 1,1 top-right) to world positions
        Vector3 minBounds = mainCam.ViewportToWorldPoint(new Vector3(0, 0, mainCam.nearClipPlane));
        Vector3 maxBounds = mainCam.ViewportToWorldPoint(new Vector3(1, 1, mainCam.nearClipPlane));

        // Clamp player inside camera bounds
        pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
        pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);

        transform.position = pos;
    }

    public void ReduceSpeed(float amount)
    {
        currentSpeed = Mathf.Clamp(currentSpeed - amount, minSpeed, maxSpeed);
    }
}
