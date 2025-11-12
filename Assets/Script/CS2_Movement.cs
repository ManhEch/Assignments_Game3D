using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CS2_Movement : MonoBehaviour
{
    [Header("Gán vào (Assign)")]
    public Transform cameraTransform;

    [Header("Tốc độ Di chuyển")]
    public float runSpeed = 8f;
    public float walkSpeed = 4f;
    public float crouchSpeed = 2f;

    [Header("Nhảy & Trọng lực")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Cúi (Crouch)")]
    public float crouchHeight = 1f;
    private float standingHeight;
    private bool isCrouching = false;

    // --- MỚI: Biến lưu lực đẩy từ bên ngoài (Bot) ---
    [Header("Lực đẩy")]
    public float botPushForce = 10f; // Lực đẩy của Bot mạnh bao nhiêu
    public float pushDamping = 5f; // Lực cản (để bạn dừng lại sau khi bị đẩy)
    private Vector3 externalMove; // Vector lưu trữ lực đẩy
    // --------------------------------------------------

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private float currentSpeed;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
        currentSpeed = runSpeed;
    }

    void Update()
    {
        // --- 1. KIỂM TRA MẶT ĐẤT ---
        bool isGrounded = controller.isGrounded;
        if (isGrounded && verticalVelocity.y < 0)
        {
            verticalVelocity.y = -2f;
        }

        // --- 2. LẤY INPUT DI CHUYỂN (A/D, W/S) ---
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move = Vector3.ClampMagnitude(move, 1f);

        // --- 3. XỬ LÝ TRẠNG THÁI (Cúi, Đi bộ) ---
        // (Logic Cúi và Đi bộ giữ nguyên... không thay đổi)
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = true;
            controller.height = crouchHeight;
            currentSpeed = crouchSpeed;
            cameraTransform.localPosition = new Vector3(0, crouchHeight * 0.45f, 0);
        }
        else if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            isCrouching = false;
            controller.height = standingHeight;
            currentSpeed = runSpeed;
            cameraTransform.localPosition = new Vector3(0, 0.7f, 0);
        }
        if (!isCrouching)
        {
            if (Input.GetKey(KeyCode.LeftShift))
                currentSpeed = walkSpeed;
            else
                currentSpeed = runSpeed;
        }

        // --- 4. ÁP DỤNG DI CHUYỂN NGANG (do Player) ---
        controller.Move(move * currentSpeed * Time.deltaTime);

        // --- 5. XỬ LÝ NHẢY (do Player) ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // --- 6. ÁP DỤNG TRỌNG LỰC ---
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);

        // --- 7. MỚI: ÁP DỤNG LỰC ĐẨY TỪ BÊN NGOÀI (do Bot) ---
        if (externalMove.magnitude > 0.1f)
        {
            // Di chuyển Player theo lực đẩy
            controller.Move(externalMove * Time.deltaTime);
            // Giảm dần lực đẩy theo thời gian (dùng Damping)
            externalMove = Vector3.Lerp(externalMove, Vector3.zero, pushDamping * Time.deltaTime);
        }
    }

    // --- 8. MỚI TINH: HÀM PHÁT HIỆN VA CHẠM CỦA CHARACTERCONTROLLER ---
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Kiểm tra xem có phải va chạm với "Bot" không
        if (hit.collider.CompareTag("Bot"))
        {
            // Lấy Rigidbody của Bot (để biết nó nặng bao nhiêu)
            Rigidbody botRb = hit.collider.GetComponent<Rigidbody>();
            if (botRb != null)
            {
                // Tính toán hướng đẩy (từ Bot đến Player)
                Vector3 pushDirection = hit.point - botRb.transform.position;
                pushDirection = pushDirection.normalized;
                pushDirection.y = 0; // Chỉ đẩy ngang

                // Gán lực đẩy vào biến 'externalMove'
                // Chúng ta dùng botPushForce CỘNG với tốc độ của bot (để bot chạy nhanh húc mạnh hơn)
                externalMove = pushDirection * (botPushForce + botRb.linearVelocity.magnitude);
            }
        }
    }
}