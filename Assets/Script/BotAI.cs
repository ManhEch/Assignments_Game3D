using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class BotAI : MonoBehaviour
{
    // (Các biến Header Tốc độ, Lực, Tấn công giữ nguyên)
    [Header("Tốc độ & Lực")]
    public float moveSpeed = 3f;
    public float turnSpeed = 5f;
    public float pushForce = 15f;
    public float jumpForce = 4f;

    [Header("Hành vi Nguy hiểm (Tấn công)")]
    public float lungeRange = 4f;
    public float lungeForce = 25f;
    public float lungeCooldown = 3f;

    [Header("Hành vi Thông minh")]
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public bool canFall = true;

    // (Chúng ta dùng lại 3 "râu" của V3)
    [Header("Tầm nhìn Ngoại vi (Whiskers)")]
    public Transform forwardWhisker;
    public Transform leftWhisker;
    public Transform rightWhisker;
    public float whiskerRadius = 0.3f;

    private Rigidbody rb;
    private bool isGrounded;
    private bool wantsToJump = false; // Dùng cho nhảy vật cản
    private Transform playerTarget;
    private bool canLunge = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // Cực kỳ quan trọng: Tìm Player bằng Tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTarget = playerObject.transform;
        }
        else
        {
            Debug.LogError("BOT AI: Không tìm thấy 'Player'! Bạn đã gán Tag 'Player' cho PlayerMoi chưa?");
        }
    }

    void Update()
    {
        // Kiểm tra chạm đất
        // Nếu 'groundCheck' chưa gán, code sẽ dừng ở đây (như lỗi của bạn)
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        }
    }

    void FixedUpdate()
    {
        // Nếu không có mục tiêu HOẶC đang rơi, bot sẽ đứng im
        if (playerTarget == null || !isGrounded)
        {
            return; // Đây là lý do nó "đứng im" nếu 1 trong 2 sai
        }

        // 1. TÍNH TOÁN HƯỚNG VÀ KHOẢNG CÁCH
        Vector3 directionToPlayer = (playerTarget.position - transform.position).normalized;
        directionToPlayer.y = 0;
        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        // 2. XOAY VỀ PHÍA PLAYER (Luôn luôn xoay)
        Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);

        // 3. KIỂM TRA TẦM NHÌN (3 RÂU AN TOÀN)
        bool hasGroundForward = Physics.CheckSphere(forwardWhisker.position, whiskerRadius, groundLayer);
        bool hasGroundLeft = Physics.CheckSphere(leftWhisker.position, whiskerRadius, groundLayer);
        bool hasGroundRight = Physics.CheckSphere(rightWhisker.position, whiskerRadius, groundLayer);

        // 4. RA QUYẾT ĐỊNH HÀNH ĐỘNG

        // ƯU TIÊN 1: TẤN CÔNG (Vồ)
        if (distanceToPlayer < lungeRange && hasGroundForward && canLunge)
        {
            StartCoroutine(LungeAttackRoutine());
        }
        // ƯU TIÊN 2: NÉ MÉP VỰC (LOGIC V3 AN TOÀN)
        else if (!hasGroundForward)
        {
            Vector3 evadeDirection;
            if (hasGroundLeft)
                evadeDirection = -transform.right; // Né sang trái
            else if (hasGroundRight)
                evadeDirection = transform.right; // Né sang phải
            else
                evadeDirection = -transform.forward; // Bị kẹt, lùi lại

            rb.MovePosition(rb.position + evadeDirection * moveSpeed * Time.fixedDeltaTime);
        }
        // ƯU TIÊN 3: ĐUỔI THEO BÌNH THƯỜNG (AN TOÀN)
        else
        {
            rb.MovePosition(rb.position + transform.forward * moveSpeed * Time.fixedDeltaTime);
        }

        // Xử lý 'wantsToJump' (dùng cho vật cản nhỏ)
        if (wantsToJump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            wantsToJump = false;
        }
    }

    // Coroutine "Vồ" (Giữ nguyên)
    IEnumerator LungeAttackRoutine()
    {
        canLunge = false;
        rb.AddForce(transform.forward * lungeForce, ForceMode.Impulse);
        yield return new WaitForSeconds(lungeCooldown);
        canLunge = true;
    }

    // Va chạm (Giữ nguyên)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                Vector3 pushDirection = (playerRb.transform.position - transform.position).normalized;
                playerRb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (isGrounded)
            {
                wantsToJump = true;
            }
        }
    }
}