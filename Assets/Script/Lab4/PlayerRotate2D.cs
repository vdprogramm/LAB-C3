using UnityEngine;
using UnityEngine.UI;

public class PlayerRotate2D : MonoBehaviour
{
    public Text angleText;

    void Update()
    {
        // Lấy vị trí chuột trên màn hình
        Vector3 mousePos = Input.mousePosition;

        // Gán khoảng cách từ camera tới mặt phẳng player
        mousePos.z = Camera.main.transform.position.y;

        // Chuyển sang tọa độ thế giới
        Vector3 worldMouse = Camera.main.ScreenToWorldPoint(mousePos);

        // Vector hướng từ player tới chuột
        Vector2 direction = worldMouse - transform.position;

        // Tính góc SignedAngle (so với trục Up)
        float angle = Vector2.SignedAngle(Vector2.up, direction);

        // Xoay player
        transform.rotation = Quaternion.Euler(0, angle, 0);

        // Hiển thị góc lên UI
        angleText.text = "Angle: " + angle.ToString("F1");
    }
}
