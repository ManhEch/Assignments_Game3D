using UnityEngine;

public class Coin : MonoBehaviour
{
    // (Bạn có thể thêm hiệu ứng particle hoặc âm thanh ở đây)
    // public GameObject pickupEffect;
    // public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        // Kiểm tra xem có phải "Player" đã va chạm không
        if (other.CompareTag("Player"))
        {
            // Tìm "Não" (LevelManager) và báo cáo: "Tôi đã được nhặt!"
            // Chúng ta sẽ dùng một "Singleton" để tìm nó
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnCoinCollected();
            }

            // (Bạn có thể chơi hiệu ứng ở đây)
            // if (pickupEffect) Instantiate(pickupEffect, transform.position, Quaternion.identity);

            // Tự hủy đồng xu
            Destroy(gameObject);
        }
    }
}