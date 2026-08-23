using UnityEngine;
using Game.Stats;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 200f;
    public float jumpForce = 5f;

    public Transform cameraTransform;

    [Header("Fall Damage")]
    [Tooltip("Kecepatan jatuh minimum (m/s) sebelum mulai kena damage - jatuh di bawah ini dianggap aman.")]
    [SerializeField] private float minFallSpeedForDamage = 6f;
    [Tooltip("Pengali damage per kecepatan jatuh di atas batas aman.")]
    [SerializeField] private float fallDamageMultiplier = 5f;

    private Rigidbody rb;
    private float xRotation = 0f;
    private bool isGrounded;
    private bool wasGrounded = true;
    private float fallVelocityY = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleMouseLook();
        HandleJump();
        CheckGround();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        Vector3 velocity = move * moveSpeed;

        rb.velocity = new Vector3(velocity.x, rb.velocity.y, velocity.z);
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void CheckGround()
    {
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 1.1f);
        Debug.DrawRay(transform.position, Vector3.down * 1.1f, Color.red);

        if (!isGrounded)
        {
            // Masih di udara - catat kecepatan jatuh paling cepat sejauh ini.
            // Dicek di sini (bukan pas landing) karena begitu Rigidbody nyentuh
            // tanah, velocity.y-nya sudah keburu di-redam fisika, jadi datanya
            // tidak akurat lagi kalau baru dibaca pas isGrounded jadi true.
            fallVelocityY = Mathf.Min(fallVelocityY, rb.velocity.y);
        }

        // Baru saja mendarat (transisi dari di udara ke di tanah).
        if (isGrounded && !wasGrounded)
        {
            ApplyFallDamage(fallVelocityY);
            fallVelocityY = 0f;
        }

        wasGrounded = isGrounded;
    }

    private void ApplyFallDamage(float velocityY)
    {
        float fallSpeed = Mathf.Abs(velocityY);
        if (fallSpeed < minFallSpeedForDamage) return;

        float damage = (fallSpeed - minFallSpeedForDamage) * fallDamageMultiplier;
        PlayerStats.Instance.TakeDamage(damage);
        Debug.Log($"[PlayerController] Fall damage: {damage:F1} (fall speed: {fallSpeed:F1} m/s)");
    }
}