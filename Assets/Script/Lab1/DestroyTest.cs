using UnityEngine;

public class DestroyTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            Destroy(gameObject);
        }
    }
}
