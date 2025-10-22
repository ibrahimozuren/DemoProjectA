using UnityEngine;
using System;

public class SimpleCameraMover : MonoBehaviour
{
    private Vector3 targetPosition;
    private float moveSpeed = 3f;
    private bool isMoving = false;

    // Kamera hareketi bitince çaðrýlacak event
    public Action OnMoveCompleted;

    // Area1Controller çaðýracak
    public void MoveTo(Vector3 newTarget, float speed = 3f)
    {
        targetPosition = newTarget;
        moveSpeed = speed;
        isMoving = true;
    }

    void Update()
    {
        if (!isMoving) return;

        // Kamerayý sadece konum olarak taþý (rotasyon deðiþmeden)
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);

        // Yaklaþýnca durdur
        if (Vector3.Distance(transform.position, targetPosition) < 0.2f)
        {
            transform.position = targetPosition;
            isMoving = false;

            // Hareket tamamlandýðýnda olayý tetikle
            OnMoveCompleted?.Invoke();
        }
    }
}
