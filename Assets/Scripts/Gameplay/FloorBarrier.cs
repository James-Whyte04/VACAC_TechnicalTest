using UnityEngine;

public class FloorBarrier : MonoBehaviour
{
    Collider collider;

    private void Start()
    {
        collider = GetComponent<Collider>();
        collider.enabled = true;
        collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.GetComponent<Product>())
            Destroy(collider.gameObject);
    }
}
