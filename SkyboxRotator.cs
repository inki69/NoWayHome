using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 1.0f;

    void Update()
    {
        float currentRotation = RenderSettings.skybox.GetFloat("_Rotation");

        float newRotation = currentRotation + (rotationSpeed * Time.deltaTime);

        RenderSettings.skybox.SetFloat("_Rotation", newRotation % 360);
    }
}