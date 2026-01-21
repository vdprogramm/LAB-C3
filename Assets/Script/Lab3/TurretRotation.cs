using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;        // Target cần xoay theo
    public float rotateSpeed = 90f; // tốc độ xoay (độ/giây)
    public bool smoothRotate = true; // bật tắt xoay mượt

    void Update()
    {
        // Tính vector hướng tới target
        Vector3 direction = target.position - transform.position;

        // Tạo rotation nhìn về target
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        if (smoothRotate)
        {
            // Xoay mượt từng chút một
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                lookRotation,
                rotateSpeed * Time.deltaTime
            );
        }
        else
        {
            // Xoay gắt ngay lập tức
            transform.rotation = lookRotation;
        }
    }
}
