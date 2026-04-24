using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class IoTDeviceClient : MonoBehaviour
{
    [Header("ESP32 Base URL")]
    public string baseUrl = "http://192.168.1.25";

    public void SendCommand(string device, string value)
    {
        StartCoroutine(SendCommandRoutine(device, value));
    }

    private IEnumerator SendCommandRoutine(string device, string value)
    {
        string url = baseUrl + "/command?device=" + device + "&value=" + value;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("IoT command sent: " + url);
            }
            else
            {
                Debug.LogError("IoT command failed: " + request.error);
            }
        }
    }
}