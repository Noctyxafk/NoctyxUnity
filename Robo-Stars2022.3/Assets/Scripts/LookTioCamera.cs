using UnityEngine;

public class LookTioCamera : MonoBehaviour
{
    private Camera _myCamera;

    private void Awake()
    {
        _myCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_myCamera != null)
            transform.LookAt(_myCamera.transform.position);
        transform.Rotate(Vector3.up * 180);
    }
    
}
