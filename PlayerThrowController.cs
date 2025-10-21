using UnityEngine;

// Attach this to the Player (Capsule)
public class PlayerThrowController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;            // forward/back
    public float turnSpeed = 120f;          // degrees/sec for keyboard rotation
    public float mouseSensitivity = 3f;     // mouse look speed (optional)

    [Header("Throwing")]
    public GameObject newspaperPrefab;      // prefab reference
    public Transform throwPoint;            // child transform in front of player
    public float throwForce = 10f;          // forward impulse
    public float upwardForce = 2f;          // upward impulse

    [Header("Raycast")]
    public LayerMask apartmentLayerMask;    // set to Apartments (optional)

    Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        // lock cursor optional:
        // Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleMovement();
        HandleLook(); // mouse or keyboard rotate
        HandleClickThrow();
    }

    void HandleMovement()
    {
        float v = Input.GetAxis("Vertical");    // W/S or Up/Down
        float h = Input.GetAxis("Horizontal");  // A/D or Left/Right for strafing

        // Move relative to player forward & right
        Vector3 move = transform.forward * v + transform.right * h;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    void HandleLook()
    {
        // Mouse-based yaw (horizontal rotate)
        float mX = Input.GetAxis("Mouse X");
        if (Mathf.Abs(mX) > 0.01f)
        {
            transform.Rotate(Vector3.up, mX * mouseSensitivity * 10f * Time.deltaTime);
        }
        else
        {
            // Keyboard rotate (left/right arrows) as fallback
            if (Input.GetKey(KeyCode.Q)) transform.Rotate(Vector3.up, -turnSpeed * Time.deltaTime);
            if (Input.GetKey(KeyCode.E)) transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime);
        }
    }

    void HandleClickThrow()
    {
        if (Input.GetMouseButtonDown(0)) // left mouse click
        {
            // Raycast from camera through mouse position
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            // Optionally use layer mask if you created a layer for apartments
            if (Physics.Raycast(ray, out hit, 100f, apartmentLayerMask))
            {
                // Hit an object on apartment layer
                ThrowAtPoint(hit.point);
            }
            else if (Physics.Raycast(ray, out hit, 100f))
            {
                // If you didn't set apartmentLayerMask, still allow hits
                // Check if the hit object is tagged Apartment
                if (hit.collider.CompareTag("Apartment"))
                {
                    ThrowAtPoint(hit.point);
                }
            }
        }
    }

    void ThrowAtPoint(Vector3 targetPoint)
    {
        if (newspaperPrefab == null || throwPoint == null) return;

        // Instantiate newspaper
        GameObject paper = Instantiate(newspaperPrefab, throwPoint.position, Quaternion.identity);

        Rigidbody rb = paper.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = paper.AddComponent<Rigidbody>();
        }

        // Calculate direction from throwPoint to target and add upward arc
        Vector3 dir = (targetPoint - throwPoint.position).normalized;
        Vector3 force = dir * throwForce + Vector3.up * upwardForce;

        rb.AddForce(force, ForceMode.Impulse);

        // Optionally rotate the paper to face travel direction
        paper.transform.forward = dir;

        // Destroy after some time to clean up
        Destroy(paper, 6f);
    }
}
