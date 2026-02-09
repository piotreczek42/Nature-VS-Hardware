using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Tu wrzucimy naszego robota
    public float smoothSpeed = 0.125f; // Jak miêkko kamera ma pod¹¿aæ (im mniej, tym wolniej)
    public Vector3 offset; // Odsuniêcie kamery (¿eby nie wesz³a w g³owê gracza)

    void LateUpdate() // LateUpdate, ¿eby kamera rusza³a siê PO ruchu gracza
    {
        if (target == null) return;

        // Gdzie chcemy, ¿eby kamera by³a:
        Vector3 desiredPosition = target.position + offset;

        // Magia wyg³adzania ruchu (Lerp):
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Przypisanie nowej pozycji (zachowujemy Z kamery, ¿eby nie zniknê³o t³o!):
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    }
}