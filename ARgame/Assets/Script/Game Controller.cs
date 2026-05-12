using UnityEngine;

public class GameController : MonoBehaviour
{
    // Hàm này sẽ được gọi khi bấm nút Quit
    public void QuitGame()
    {
        // 1. Lệnh này dành cho khi game đã xuất ra file .exe hoặc .apk
        Application.Quit();

        // 2. Lệnh này chỉ dành cho lúc bạn đang test trong Unity Editor
        // Nó giúp nút Quit có tác dụng ngay cả khi chưa xuất bản game
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

        Debug.Log("Game đang thoát...");
    }
}