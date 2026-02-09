using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class TwoBitCounter : MonoBehaviour
{
    [Header("3D TextMeshPro Outputs")]
    public TextMeshPro q0Text;
    public TextMeshPro q1Text;

    private int counter = 0;

    void OnEnable()
    {
        UpdateDisplay();
    }

    void Update()
    {
        if (!enabled) return;
        if (!gameObject.activeInHierarchy) return;
        if (Touchscreen.current == null) return;

        var touch = Touchscreen.current.primaryTouch;

        if (!touch.press.wasPressedThisFrame)
            return;

        Vector2 pos = touch.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(pos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (!hit.transform.IsChildOf(transform))
                return;

            IncrementCounter();
        }
    }

    void IncrementCounter()
    {
        counter = (counter + 1) % 4;
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        int q0 = counter & 1;
        int q1 = (counter >> 1) & 1;

        SetBitText(q0Text, q0);
        SetBitText(q1Text, q1);
    }

    void SetBitText(TextMeshPro text, int value)
    {
        if (text == null) return;

        text.text = value.ToString();
        text.color = (value == 1) ? Color.green : Color.red;
    }
}
