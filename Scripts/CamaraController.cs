using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{

    private const float y_min = -50.0f;
    private const float y_max = 70.0f;

    public Transform lookAt;

    // public Transform Player;

    public float distance = 5.0f;
    private float current_X = 0.0f;
    private float current_Y = 35.0f;
    public float sensivity = 100.0f;

    private static CameraMove instance;

    private void Awake()
    {
        // to prevent duplicates
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void LateUpdate()
    {

        current_X += Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
        current_Y += Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

        current_Y = Mathf.Clamp(current_Y, y_min, y_max);

        Vector3 Direction = new Vector3(0, 0, -distance);
        Quaternion rotation = Quaternion.Euler(current_Y, current_X, 0);
         
        // So that the camera is looking at the upper body, not the feet
        Vector3 desiredPosition = (lookAt.position + Vector3.up * 1.0f) + rotation * Direction;

        // for collision with walls

        if (Physics.Raycast(lookAt.position, desiredPosition - lookAt.position, out RaycastHit hit, distance))
        {
            transform.position = hit.point;
        }
        else
        {
            transform.position = desiredPosition;
        }

        transform.LookAt(lookAt.position);
    }
}