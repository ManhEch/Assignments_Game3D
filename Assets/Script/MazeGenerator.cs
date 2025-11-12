using UnityEngine;
using System.Collections.Generic; // Cần dùng cho List

public class MazeGenerator : MonoBehaviour
{
    // === 1. BIẾN ĐỂ GÁN TRONG INSPECTOR ===
    [Header("Kích thước Mê Cung")]
    public int width = 20; // Chiều rộng
    public int height = 20; // Chiều cao

    [Header("Các Prefab (Kéo thả vào)")]
    public GameObject groundPrefab; // Prefab sàn
    public GameObject wallPrefab;   // Prefab tường
    public GameObject playerPrefab; // Prefab điểm bắt đầu
    public GameObject endPrefab;    // Prefab điểm kết thúc
    public GameObject coinPrefab;   // Prefab coin

    [Header("Tùy chỉnh Coin")]
    [Range(0, 1)] // Thanh trượt từ 0 đến 1
    public float coinSpawnChance = 0.1f; // 10% cơ hội spawn coin mỗi ô

    // === 2. BIẾN NỘI BỘ CHO THUẬT TOÁN ===

    // Một "Cell" (ô) trong mê cung
    private class Cell
    {
        public bool visited = false;      // Đã được thăm hay chưa
        public GameObject wallLeft;     // Tường bên trái
        public GameObject wallBottom;   // Tường bên dưới
    }

    private Cell[,] maze; // Mảng 2D chứa toàn bộ mê cung

    // === 3. HÀM CHÍNH ===

    void Start()
    {
        // 1. Tạo ra mê cung (sàn và tường)
        GenerateMaze();

        // 2. Đặt điểm bắt đầu, kết thúc và coin
        SpawnObjects();
    }

    // Hàm tạo sàn và tất cả các tường
    void GenerateMaze()
    {
        // Khởi tạo sàn
        maze = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = new Cell();

                // Tạo sàn tại mỗi ô (vị trí x, 0, y)
                Instantiate(groundPrefab, new Vector3(x, 0, y), Quaternion.identity, transform);

                // Tạo tường bên trái và bên dưới cho mỗi ô
                // Chúng ta dùng transform.position.y để tường đặt cao bằng 1/2 chiều cao của nó
                float wallHeight = wallPrefab.transform.position.y + 0.5f;

                maze[x, y].wallLeft = Instantiate(wallPrefab, new Vector3(x - 0.5f, wallHeight, y), Quaternion.identity, transform);
                maze[x, y].wallBottom = Instantiate(wallPrefab, new Vector3(x, wallHeight, y - 0.5f), Quaternion.Euler(0, 90, 0), transform); // Xoay 90 độ
            }
        }

        // Tạo 2 tường bao bên ngoài (Bên phải và bên trên)
        float outerWallHeight = wallPrefab.transform.position.y + 0.5f;
        for (int x = 0; x < width; x++)
        {
            Instantiate(wallPrefab, new Vector3(x, outerWallHeight, height - 0.5f), Quaternion.Euler(0, 90, 0), transform);
        }
        for (int y = 0; y < height; y++)
        {
            Instantiate(wallPrefab, new Vector3(width - 0.5f, outerWallHeight, y), Quaternion.identity, transform);
        }

        // 3. Chạy thuật toán "Đệ quy" để đục tường, tạo lối đi
        VisitCell(0, 0); // Bắt đầu từ ô (0, 0)
    }

    // Thuật toán Recursive Backtracking (Đệ quy quay lui)
    void VisitCell(int x, int y)
    {
        maze[x, y].visited = true; // Đánh dấu ô này đã thăm

        // Tạo danh sách 4 hướng đi ngẫu nhiên (0=Lên, 1=Xuống, 2=Trái, 3=Phải)
        List<int> directions = new List<int> { 0, 1, 2, 3 };
        Shuffle(directions); // Xáo trộn danh sách

        // Thử đi theo các hướng đã xáo trộn
        foreach (int dir in directions)
        {
            int newX = x, newY = y;

            // Tính toán tọa độ ô mới
            if (dir == 0 && y + 1 < height) { newY++; } // Lên
            else if (dir == 1 && y - 1 >= 0) { newY--; } // Xuống
            else if (dir == 2 && x - 1 >= 0) { newX--; } // Trái
            else if (dir == 3 && x + 1 < width) { newX++; } // Phải

            // Nếu ô mới hợp lệ VÀ chưa được thăm
            if (newX != x || newY != y) // Đảm bảo là đã di chuyển
            {
                if (!maze[newX, newY].visited)
                {
                    // Phá bức tường giữa ô hiện tại và ô mới
                    if (dir == 0) { Destroy(maze[x, y + 1].wallBottom); } // Phá tường dưới của ô trên
                    else if (dir == 1) { Destroy(maze[x, y].wallBottom); } // Phá tường dưới của ô hiện tại
                    else if (dir == 2) { Destroy(maze[x, y].wallLeft); } // Phá tường trái của ô hiện tại
                    else if (dir == 3) { Destroy(maze[x + 1, y].wallLeft); } // Phá tường trái của ô bên phải

                    // Đệ quy: tiếp tục thăm ô mới
                    VisitCell(newX, newY);
                }
            }
        }
    }

    // Hàm sinh các vật thể
    void SpawnObjects()
    {
        // 1. Sinh Điểm bắt đầu (Player)
        // Vị trí: Ô (0, 0), ở độ cao 1f (hoặc tùy bạn)
        Instantiate(playerPrefab, new Vector3(0, 1f, 0), Quaternion.identity);

        // 2. Sinh Điểm kết thúc
        // Vị trí: Ô (width-1, height-1), ở độ cao 1f
        Instantiate(endPrefab, new Vector3(width - 1, 1f, height - 1), Quaternion.identity);

        // 3. Sinh Coins ngẫu nhiên
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Bỏ qua ô bắt đầu và kết thúc
                if ((x == 0 && y == 0) || (x == width - 1 && y == height - 1))
                {
                    continue;
                }

                // Tỷ lệ sinh coin
                if (Random.value < coinSpawnChance) // Random.value trả về số ngẫu nhiên từ 0.0 đến 1.0
                {
                    Instantiate(coinPrefab, new Vector3(x, 1f, y), Quaternion.identity);
                }
            }
        }
    }

    // Hàm xáo trộn một danh sách (Thuật toán Fisher-Yates)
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
}