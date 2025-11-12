using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    // --- MỚI: Singleton (Để các script khác tìm thấy "Não") ---
    public static LevelManager Instance { get; private set; }
    // -----------------------------------------------------------

    [Header("Kích thước Sàn Đấu")]
    public int width = 30;
    public int height = 30;

    [Header("Các Prefab (Kéo thả vào)")]
    public GameObject groundPrefab;
    public GameObject playerPrefab;
    public GameObject coinPrefab;
    public GameObject botPrefab;

    [Header("Vật liệu (Kéo vào)")]
    public Material winMaterial;

    [Header("Vật cản (Obstacles)")]
    public GameObject obstaclePrefab;
    [Range(0, 1)]
    public float obstacleSpawnChance = 0.15f;
    public float lowObstacleHeight = 0.5f;
    public float highObstacleHeight = 2.0f;

    [Header("Bot AI")]
    public int numberOfBots = 3;

    // --- MỚI: LOGIC QUẢN LÝ XU ---
    [Header("Quản lý Xu (Coin)")]
    public int requiredCoinsToWin = 10; // Số xu BẠN NHẬP VÀO
    public int maxCoinsOnMap = 5; // Số xu tối đa có trên map cùng lúc
    public float coinSpawnInterval = 3f; // Cứ 3 giây tạo 1 xu mới

    private int currentCoinsCollected = 0; // Số xu đã nhặt
    private int currentCoinsOnMap = 0; // Số xu đang có
    // ------------------------------------

    [Header("Tùy chỉnh Game")]
    public float startTime = 3f;
    public float fallDelay = 0.05f;

    private List<TileBehaviour> allTiles = new List<TileBehaviour>();

    // --- MỚI: Hàm Awake (Dùng cho Singleton) ---
    void Awake()
    {
        // Khởi tạo Singleton (Não)
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Đảm bảo chỉ có 1 "Não" duy nhất
        }
    }

    void Start()
    {
        GenerateGrid();
        SpawnObjects();
        StartCoroutine(GameLoop());

        // --- MỚI: Bắt đầu vòng lặp tạo xu ---
        StartCoroutine(CoinSpawningRoutine());
    }

    // (Hàm GenerateGrid() giữ nguyên, không cần thay đổi)
    void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = new Vector3(x, 0, y);
                GameObject tileObject = Instantiate(groundPrefab, pos, Quaternion.identity, transform);

                if (x == width - 1 && y == height - 1)
                {
                    Renderer tileRenderer = tileObject.GetComponent<Renderer>();
                    if (tileRenderer != null && winMaterial != null)
                    {
                        tileRenderer.material = winMaterial;
                    }
                    tileObject.AddComponent<WinZone>();
                    Collider tileCollider = tileObject.GetComponent<Collider>();
                    if (tileCollider != null)
                    {
                        tileCollider.isTrigger = true;
                    }
                    TileBehaviour winTileScript = tileObject.GetComponent<TileBehaviour>();
                    if (winTileScript != null)
                    {
                        winTileScript.enabled = false;
                    }
                }
                else
                {
                    TileBehaviour tileScript = tileObject.GetComponent<TileBehaviour>();
                    if (tileScript != null)
                    {
                        allTiles.Add(tileScript);
                    }

                    bool isNearPlayerStart = (x <= 1 && y <= 1);
                    bool isNearWinZone = (x >= width - 2 && y >= height - 2);

                    if (!isNearPlayerStart && !isNearWinZone && Random.value < obstacleSpawnChance && obstaclePrefab != null)
                    {
                        float obstacleHeight = (Random.value < 0.7f) ? lowObstacleHeight : highObstacleHeight;
                        Vector3 obsPos = new Vector3(x, obstacleHeight / 2, y);
                        GameObject obstacle = Instantiate(obstaclePrefab, obsPos, Quaternion.identity, transform);
                        obstacle.transform.localScale = new Vector3(0.8f, obstacleHeight, 0.8f);
                    }
                }
            }
        }
    }

    // (Hàm SpawnObjects() và GetRandomSpawnPosition() giữ nguyên)
    void SpawnObjects()
    {
        Instantiate(playerPrefab, new Vector3(0, 1f, 0), Quaternion.identity);
        for (int i = 0; i < numberOfBots; i++)
        {
            Vector3 botSpawnPos = GetRandomSpawnPosition(1, width - 1, 1, height - 1);
            Instantiate(botPrefab, new Vector3(botSpawnPos.x, 1f, botSpawnPos.z), Quaternion.identity);
        }
    }
    Vector3 GetRandomSpawnPosition(int minX, int maxX, int minZ, int maxZ)
    {
        Vector3 spawnPos = Vector3.zero;
        int maxAttempts = 100;
        for (int i = 0; i < maxAttempts; i++)
        {
            int randomX = Random.Range(minX, maxX);
            int randomZ = Random.Range(minZ, maxZ);
            if (!((randomX == 0 && randomZ == 0) || (randomX == width - 1 && randomZ == height - 1)))
            {
                spawnPos = new Vector3(randomX, 0, randomZ);
                return spawnPos;
            }
        }
        return new Vector3(width / 2, 0, height / 2); // Vị trí dự phòng
    }

    // (Hàm GameLoop() và Shuffle() giữ nguyên)
    IEnumerator GameLoop()
    {
        yield return new WaitForSeconds(startTime);
        Shuffle(allTiles);
        foreach (TileBehaviour tile in allTiles)
        {
            tile.StartFalling();
            yield return new WaitForSeconds(fallDelay);
        }
    }
    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    // --- MỚI TINH: CÁC HÀM QUẢN LÝ XU ---

    // 1. Coroutine tạo xu liên tục
    IEnumerator CoinSpawningRoutine()
    {
        // Vòng lặp này chạy mãi mãi
        while (true)
        {
            // Chỉ tạo xu nếu số xu trên map < mức tối đa
            if (currentCoinsOnMap < maxCoinsOnMap)
            {
                SpawnSingleCoin();
            }
            // Chờ N giây rồi lặp lại
            yield return new WaitForSeconds(coinSpawnInterval);
        }
    }

    // 2. Hàm tạo 1 đồng xu ngẫu nhiên
    void SpawnSingleCoin()
    {
        // Lấy 1 vị trí ngẫu nhiên (dùng lại hàm cũ)
        Vector3 spawnPos = GetRandomSpawnPosition(1, width - 1, 1, height - 1);
        Vector3 coinActualPos = new Vector3(spawnPos.x, 1f, spawnPos.z);

        // Kiểm tra xem vị trí đó có bị vướng vật cản không
        // (Chúng ta tạo 1 hình cầu vô hình để "quét")
        if (!Physics.CheckSphere(coinActualPos, 0.5f))
        {
            // Vị trí an toàn -> Tạo xu
            Instantiate(coinPrefab, coinActualPos, Quaternion.identity);
            currentCoinsOnMap++; // Tăng số xu đang có
        }
        // Nếu không an toàn (vướng), nó sẽ bỏ qua và thử lại ở lần lặp sau
    }

    // 3. Hàm công khai (Public) để 'Coin.cs' gọi
    public void OnCoinCollected()
    {
        currentCoinsCollected++; // Tăng số xu đã nhặt
        currentCoinsOnMap--; // Giảm số xu đang có

        // Bạn có thể thêm code UI (Hiển thị điểm) ở đây
        Debug.Log("Đã nhặt xu! Tổng cộng: " + currentCoinsCollected + " / " + requiredCoinsToWin);
    }

    // 4. Hàm công khai để 'WinZone.cs' gọi
    public bool HasEnoughCoins()
    {
        return currentCoinsCollected >= requiredCoinsToWin;
    }
}