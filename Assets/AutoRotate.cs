using UnityEngine;

public class AutoRotate : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 100, 0);
    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
