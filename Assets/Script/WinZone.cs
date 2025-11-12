using UnityEngine;
using UnityEngine.SceneManagement;

public class WinZone : MonoBehaviour
{
    // (Bạn có thể thêm âm thanh "mở khóa" hoặc "bị khóa" ở đây)
    // public AudioClip winSound;
    // public AudioClip lockedSound;

    private void OnTriggerEnter(Collider other)
    {
        // 1. Kiểm tra có phải Player không
        if (other.CompareTag("Player"))
        {
            // 2. --- NÂNG CẤP LOGIC ---
            // Hỏi "Não" (LevelManager) xem đã đủ xu chưa
            if (LevelManager.Instance != null && LevelManager.Instance.HasEnoughCoins())
            {
                // ĐỦ XU -> BẠN THẮNG!
                Debug.Log("BẠN THẮNG! Đã thu thập đủ xu!");
                // (Bạn có thể chơi âm thanh chiến thắng ở đây)

                // Load lại màn (hoặc load màn tiếp theo)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else
            {
                // CHƯA ĐỦ XU -> KHÔNG CÓ GÌ XẢY RA
                // (Bạn có thể chơi âm thanh "bị khóa" ở đây)
                Debug.Log("CHƯA ĐỦ XU! Cần " + LevelManager.Instance.requiredCoinsToWin + " xu.");
            }
        }
    }
}