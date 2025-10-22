using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // Takip edilecek nesne (küp)
    public Vector3 offset = new Vector3(-12, 18, 12); // Kamera ile hedef arasý fark
    public float followSpeed = 5f;    // Kameranýn hedefe yaklaþma hýzý
    public float rotateSpeed = 5f;    // yön deðiþtirme hýzý

    void LateUpdate()
    {
        if (target == null) return;

        // Hedefin konumuna offset ile yaklaþ
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Kamerayý hedefe döndür (yumuþak geçiþli)
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotateSpeed * Time.deltaTime);
    }
}
