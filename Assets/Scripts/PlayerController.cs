using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public Transform centerPoint;
    public float radius = 10f;
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    // 0 = дивиться чітко вперед по траєкторії
    // -90 або 90 = дивиться боком на центр
    public float yRotationOffset = 0f;

    private Rigidbody rb;
    private float currentAngle = 0f;
    private Vector3 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;

        if (centerPoint != null)
        {
            Vector3 diff = transform.position - centerPoint.position;
            currentAngle = Mathf.Atan2(diff.z, diff.x);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
    }

    void FixedUpdate()
    {
        if (centerPoint == null) return;

        float angularVelocity = moveSpeed / radius;
        currentAngle += angularVelocity * Time.fixedDeltaTime;

        float nextX = centerPoint.position.x + Mathf.Cos(currentAngle) * radius;
        float nextZ = centerPoint.position.z + Mathf.Sin(currentAngle) * radius;

        Vector3 nextPosition = new Vector3(nextX, rb.position.y, nextZ);
        rb.MovePosition(nextPosition);

        // --- ЖОРСТКЕ ОБЕРТАННЯ ПО Y НАВКОЛО ЦЕНТРА ---
        // currentAngle рахується в радіанах. Множимо на Rad2Deg, щоб отримати градуси.
        // Знак мінус стоїть, бо Unity обертає в інший бік за замовчуванням.
        float angleInDegrees = -currentAngle * Mathf.Rad2Deg;

        // Передаємо точний кут в Euler. Вісь Y крутиться, осі X та Z стоять на нулі.
        rb.MoveRotation(Quaternion.Euler(0f, angleInDegrees + yRotationOffset, 0f));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            transform.position = startPosition;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (centerPoint != null)
            {
                Vector3 diff = startPosition - centerPoint.position;
                currentAngle = Mathf.Atan2(diff.z, diff.x);
            }
        }
    }
}