using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5.0f;
    public float flySpeed = 5.0f;

    private Animator anim;
    private int flyDirection = 0; // 1: Bay lên, -1: Bay xuống, 0: Đứng yên
    private float verticalFlyValue = 0f; // Giá trị từ -1 đến 1 gửi vào Blend Tree

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        HandleFlyingLogic();
    }

    private void HandleFlyingLogic()
    {
        // Smooth giá trị verticalFlyValue tiến tới flyDirection (-1, 0, hoặc 1)
        verticalFlyValue = Mathf.MoveTowards(verticalFlyValue, flyDirection, Time.deltaTime * 3f);

        // 1. Logic di chuyển theo trục Y
        if (Mathf.Abs(verticalFlyValue) > 0.01f)
        {
            // Kiểm tra logic đáp đất: Nếu đang đi xuống và sát đất thì dừng nhẹ
            float currentHeight = transform.localPosition.y;
            float finalMoveValue = verticalFlyValue;

            if (flyDirection == -1 && currentHeight < 0.2f)
            {
                finalMoveValue = 0; // Chạm đất thì không xuống thêm nữa
            }

            transform.Translate(Vector3.up * finalMoveValue * flySpeed * Time.deltaTime);
        }

        // 2. Gửi giá trị vào Blend Tree (Biến flyUp trong Animator)
        if (anim != null)
        {
            anim.SetFloat("flyUp", verticalFlyValue);
        }
    }

    public void HandleMovement(float horizontal, float vertical)
    {
        Vector3 direction = new Vector3(horizontal, 0, vertical);
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }

        // Gửi thêm giá trị ngang cho Blend Tree nếu cần (Xoay trái/phải)
        if (anim != null)
        {
            anim.SetFloat("TurnValue", horizontal, 0.1f, Time.deltaTime);
        }
    }

    // Hàm gọi từ UI Controller (Sử dụng Event Trigger thay vì Button Click)
    public void SetFlyDirection(int dir)
    {
        flyDirection = dir;
    }
}