using UnityEngine;

public class ARBoardHolder : MonoBehaviour
{
    private Transform _mainCamera;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FaceCameraY();
    }
    
    private void FaceCameraY()
    {
        if (_mainCamera == null && Camera.main != null) _mainCamera = Camera.main.transform;
        if (_mainCamera == null) return;

        Vector3 dir = _mainCamera.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.000001f)
            transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);
    }
}
