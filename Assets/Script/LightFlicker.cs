using UnityEngine;

// Tự động yêu cầu component 'Light'
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [Header("Cài đặt Nhấp nháy")]

    // Cường độ sáng thấp nhất
    public float minIntensity = 0.5f;

    // Cường độ sáng cao nhất
    public float maxIntensity = 1.5f;

    // Tốc độ nhấp nháy
    public float flickerSpeed = 0.1f;

    private Light pointLight; // Biến lưu trữ component Ánh sáng
    private float baseIntensity; // Cường độ gốc
    private float targetIntensity; // Cường độ mục tiêu
    private float lastChangeTime;

    void Start()
    {
        // Lấy component Ánh sáng gán vào biến
        pointLight = GetComponent<Light>();

        // Lưu lại cường độ gốc bạn đã đặt trong Inspector
        baseIntensity = pointLight.intensity;

        lastChangeTime = Time.time;
        targetIntensity = baseIntensity; // Bắt đầu bằng cường độ gốc
    }

    void Update()
    {
        // Nếu đã đến lúc thay đổi mục tiêu
        if (Time.time - lastChangeTime > flickerSpeed)
        {
            // Tính toán một cường độ mục tiêu mới ngẫu nhiên
            // Nó sẽ nằm trong khoảng (gốc * thấp nhất) và (gốc * cao nhất)
            targetIntensity = baseIntensity * Random.Range(minIntensity, maxIntensity);
            lastChangeTime = Time.time; // Reset đồng hồ
        }

        // Thay đổi cường độ ánh sáng một cách mượt mà (Lerp)
        // để nó "lung linh" chứ không "nhảy giật"
        pointLight.intensity = Mathf.Lerp(pointLight.intensity, targetIntensity, Time.deltaTime * 5f);
    }
}