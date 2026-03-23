using UnityEngine;

public class CanvasSwitcher : MonoBehaviour
{
    [Tooltip("Canvas, который будет выключен")]
    public Canvas canvasToDisable;

    [Tooltip("Canvas, который будет включен")]
    public Canvas canvasToEnable;

    public void SwitchCanvas()
    {
        if (canvasToDisable != null)
            canvasToDisable.gameObject.SetActive(false);

        if (canvasToEnable != null)
            canvasToEnable.gameObject.SetActive(true);
    }
}