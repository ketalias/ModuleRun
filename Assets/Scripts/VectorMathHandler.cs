using UnityEngine;
using TMPro; 

public class VectorMathHandler : MonoBehaviour
{
    public TextMeshProUGUI outputText;

    void Start()
    {
        // Вхідні дані
        Vector3 a = new Vector3(1, 0, -7);
        Vector3 b = new Vector3(2, -5, -6);

        Vector3 sum = new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        float magnitude = Mathf.Sqrt(sum.x * sum.x + sum.y * sum.y + sum.z * sum.z);
        Vector3 manualNorm = new Vector3(sum.x / magnitude, sum.y / magnitude, sum.z / magnitude);

        Vector3 autoNorm = (a + b).normalized;

        if (outputText != null)
        {
            outputText.text = "Результат контрольної:\n" +
                              "Сума: " + sum.ToString() + "\n" +
                              "Магнітуда: " + magnitude.ToString("F3") + "\n" +
                              "Нормалізовано (ручна): " + manualNorm.ToString("F3") + "\n" +
                              "Нормалізовано (Unity): " + autoNorm.ToString("F3");
        }
    }
}