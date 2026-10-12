using UnityEngine;

public class PlaceObjects : MonoBehaviour
{
    public LayerMask layer;
    public float rotateSpeed = 50.0f;

    private void Start() {
        PositionObject();
    }

    private void Update()
    {
        PositionObject();
        if (Input.GetMouseButtonDown(0))
        {
            if (TryGetComponent<AutoCarCreate>(out var autoCreate))
            {
                autoCreate.enabled = true;
            }
            Destroy(this);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            transform.Rotate(Vector3.up * Time.deltaTime * rotateSpeed);
        }
    }

    private void PositionObject()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100.0f, layer))
        {
            transform.position = hit.point;
        }
    }
}