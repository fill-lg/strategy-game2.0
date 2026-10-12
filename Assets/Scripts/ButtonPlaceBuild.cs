using UnityEngine;

public class ButtonPlaceBuild : MonoBehaviour
{
    public GameObject building;

    public void PlaceBuild()
    {
        if (building != null)
        {
            Instantiate(building, Vector3.zero, Quaternion.identity);
        }
    }
}