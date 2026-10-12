using UnityEngine;

public class CamerControll : MonoBehaviour
{
    public float rotateSpeed = 10.0f, speed = 10.0f,zoomSpeed = 10.0f;

    private float _nult = 1.0f;
    private void Update() {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");
        float rotate = 0.0f;
        if (Input.GetKey(KeyCode.Q))
        {
            rotate = -1.0f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotate = 1.0f;
        }

        _nult = Input.GetKey(KeyCode.LeftShift) ? 2f: 1f;
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime * rotate *_nult, Space.World);
        transform.Translate(new Vector3(hor,0,ver)*Time.deltaTime * speed * _nult,Space.Self);

        transform.position += transform.up * zoomSpeed * Time.deltaTime * Input.GetAxis("Mouse ScrollWheel");

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x,-33.5f,16.3f),
            Mathf.Clamp(transform.position.y,12.0f,30.0f),
            Mathf.Clamp(transform.position.z,-35.3f,65.7f)
        );
    }
}