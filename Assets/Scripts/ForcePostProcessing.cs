using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Forces post-processing to be enabled on the camera
/// Attach this to your Main Camera
/// </summary>
public class ForcePostProcessing : MonoBehaviour
{
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            var cameraData = cam.GetUniversalAdditionalCameraData();
            if (cameraData != null)
            {
                cameraData.renderPostProcessing = true;
                Debug.Log("✓ Post-processing ENABLED on camera: " + gameObject.name);
            }
            else
            {
                Debug.LogError("✗ Camera does not have UniversalAdditionalCameraData component!");
            }
        }
    }
}
