using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SelectController : MonoBehaviour
{
    public GameObject cube;
    public List<GameObject> players = new List<GameObject>();
    private GameObject _cubeSelection;
    private Camera _cam;
    public LayerMask layer, layerMask;
    private RaycastHit _hit;

    private void Awake() {
        _cam = GetComponent<Camera>();
    }

    private void Update() {
        if (Input.GetMouseButtonDown(0) && players.Count > 0)
        {
            Ray ray = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit agentTarget, 100.0f, layer))
            {
                foreach (var el in players)
                {
                    if (el != null && el.TryGetComponent<NavMeshAgent>(out var agent))
                    {
                        agent.SetDestination(agentTarget.point);
                    }
                }
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            foreach (var el in players)
            {
                if (el != null && el.transform.childCount > 0)
                {
                    el.transform.GetChild(0).gameObject.SetActive(false);
                }
            }

            players.Clear();

            Ray ray = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out _hit, 100.0f, layer))
            {
                _cubeSelection = Instantiate(cube, new Vector3(_hit.point.x, 1, _hit.point.z), Quaternion.identity);
            }
        }
        if (Input.GetMouseButtonUp(1) && _cubeSelection != null)
        {
            if (_cubeSelection.transform.childCount > 0)
            {
                RaycastHit[] hits = Physics.BoxCastAll(
                    _cubeSelection.transform.GetChild(0).position,
                    _cubeSelection.transform.localScale / 2,
                    Vector3.down,
                    Quaternion.identity,
                    0,
                    layerMask);

                foreach (var el in hits)
                {
                    if (el.collider.CompareTag("Enemy")) continue;
                    
                    GameObject obj = el.transform.gameObject;
                    players.Add(obj);
                    if (obj.transform.childCount > 0)
                    {
                        obj.transform.GetChild(0).gameObject.SetActive(true);
                    }
                }
            }

            Destroy(_cubeSelection);
            _cubeSelection = null;
        }
        if (_cubeSelection != null)
        {
            Ray ray = _cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hitDrag, 100.0f, layer))
            {
                float xScale = (_hit.point.x - hitDrag.point.x) * -1;
                float zScale = (_hit.point.z - hitDrag.point.z) * -1;

                if (xScale < 0.0f && zScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(0, 180, 0);
                else if (xScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(0, 0, 180);
                else if (zScale < 0.0f)
                    _cubeSelection.transform.localRotation = Quaternion.Euler(180, 0, 0);
                else
                    _cubeSelection.transform.localRotation = Quaternion.Euler(0, 0, 0);
                
                _cubeSelection.transform.localScale = new Vector3(Mathf.Abs(xScale), 1, Mathf.Abs(zScale));
            }
        }
    }
}