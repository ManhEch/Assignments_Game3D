using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            Debug.Log("You reached the exit!");
            // ví dụ reload scene hoặc show win UI
            // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
