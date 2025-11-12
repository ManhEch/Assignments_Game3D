using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Tốc độ di chuyển")]
    public float moveSpeed = 5f;

    [Header("Nhảy (Jump)")]
    public float jumpForce = 5f; // Lực nhảy    

    // (1) Kéo vật thể "GroundCheck" vào đây
    public Transform groundCheck;

    // (2) Chọn Layer "Ground" trong Inspector  
    public LayerMask groundLayer;

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool isGrounded;
    private bool wantsToJump = false; // Cờ báo hiệu muốn nhảy

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // --- CẬP NHẬT DI CHUYỂN (giữ nguyên) ---
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D
        float moveZ = Input.GetAxisRaw("Vertical");   // W/S
        moveInput = new Vector3(moveX, 0f, moveZ).normalized;

        // --- MỚI: KIỂM TRA ĐIỀU KIỆN NHẢY ---

        // 1. Kiểm tra xem có đang chạm đất không
        // Nó sẽ tạo một hình cầu vô hình ở 'groundCheck' để xem có chạm 'groundLayer' không
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        // 2. Nếu đang trên mặt đất VÀ nhấn nút Space
        if (isGrounded && Input.GetButtonDown("Jump")) // "Jump" mặc định là phím Space
        {
            wantsToJump = true; // Bật cờ, báo cho FixedUpdate biết
        }
    }

    void FixedUpdate()
    {
        // --- ÁP DỤNG DI CHUYỂN (giữ nguyên) ---
        Vector3 moveDirection = transform.TransformDirection(moveInput);
        rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);

        // --- MỚI: ÁP DỤNG LỰC NHẢY ---
        if (wantsToJump)
        {
            // Thêm một lực đẩy Y (V.up) lên trên
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            wantsToJump = false; // Tắt cờ ngay lập tức
        }
    }
}