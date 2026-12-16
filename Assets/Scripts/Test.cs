using UnityEngine;

public class Test : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Conveyor conveyor = other.GetComponent<Conveyor>();
    }
}
