using UnityEngine;
using UnityEngine.SceneManagement; // Cần để load lại game

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Nếu vật thể va chạm có Tag là "Player"
        if (other.CompareTag("Player"))
        {
            // Load lại màn chơi hiện tại
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}