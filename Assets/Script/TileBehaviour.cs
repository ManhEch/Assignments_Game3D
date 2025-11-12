using UnityEngine;
using System.Collections; // Cần dùng cho Coroutine

public class TileBehaviour : MonoBehaviour
{
    // Biến để kiểm tra xem gạch có đang rơi không
    private bool isFalling = false;

    // Thời gian cảnh báo (đổi màu) trước khi rơi
    public float warningTime = 0.5f;

    // Thời gian tồn tại sau khi rơi (để dọn dẹp)
    public float destroyTime = 2f;

    // Đây là hàm "công tắc" mà LevelManager sẽ gọi
    public void StartFalling()
    {
        // Nếu chưa rơi thì mới bắt đầu
        if (!isFalling)
        {
            isFalling = true;
            // Bắt đầu chuỗi hành động "Rơi"
            StartCoroutine(FallSequence());
        }
    }

    // Coroutine: Một chuỗi hành động diễn ra theo thời gian
    IEnumerator FallSequence()
    {
        // 1. Cảnh báo: Đổi màu sang Đỏ
        GetComponent<Renderer>().material.color = Color.red;

        // 2. Chờ hết thời gian cảnh báo
        yield return new WaitForSeconds(warningTime);

        // 3. Rơi: Thêm một Rigidbody để nó bị trọng lực kéo xuống
        if (GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = true; // Bật trọng lực
        }

        // 4. Dọn dẹp: Hủy vật thể này sau [destroyTime] giây
        Destroy(gameObject, destroyTime);
    }
}