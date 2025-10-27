using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    public Transform player;
    public float mouseSensitive = 2f;

    private float _cameraVerticalRotation = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float _inputX = Input.GetAxis("Mouse X");
        float _inputY = Input.GetAxis("Mouse Y");

        _inputX *= mouseSensitive;
        _inputY *= mouseSensitive;

        // Pitch
        _cameraVerticalRotation -= _inputY;
        _cameraVerticalRotation = Mathf.Clamp(_cameraVerticalRotation, -90.0f, 90.0f);
        transform.localEulerAngles = Vector3.right * _cameraVerticalRotation;

        // Yaw
        player.Rotate(Vector3.up * _inputX);

    }
}
