using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRButtonIoT : MonoBehaviour
{
    [Header("IoT Client")]
    public IoTDeviceClient iotClient;

    [Header("Command")]
    public string deviceName = "led";
    public string value = "1";

    [Header("Button Visual")]
    public Transform buttonVisual;
    public Vector3 pressedOffset = new Vector3(0f, -0.03f, 0f);

    private Vector3 originalLocalPosition;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        if (buttonVisual != null)
        {
            originalLocalPosition = buttonVisual.localPosition;
        }
    }

    private void OnEnable()
    {
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnButtonPressed);
            interactable.selectExited.AddListener(OnButtonReleased);
        }
    }

    private void OnDisable()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnButtonPressed);
            interactable.selectExited.RemoveListener(OnButtonReleased);
        }
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        if (buttonVisual != null)
        {
            buttonVisual.localPosition = originalLocalPosition + pressedOffset;
        }

        if (iotClient == null)
        {
            Debug.LogError("IoT Client belum diisi pada " + gameObject.name);
            return;
        }

        iotClient.SendCommand(deviceName, value);
        Debug.Log("XR Button sent IoT command: " + deviceName + " = " + value);
    }

    private void OnButtonReleased(SelectExitEventArgs args)
    {
        if (buttonVisual != null)
        {
            buttonVisual.localPosition = originalLocalPosition;
        }
    }
}