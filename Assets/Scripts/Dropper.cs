using System.Collections;
using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] GameObject productPrefab;
    [SerializeField] float dropDelay = 5.0f;
    [SerializeField] Transform productSpawnLocation;
    Coroutine dropperCoroutine;

    private void Start()
    {
        EnableDropper();
    }

    public void EnableDropper()
    {
        if (dropperCoroutine != null)
            return;
        dropperCoroutine = StartCoroutine(DropPropAfterTime());
    }

    public void DisableDropper()
    {
        if (dropperCoroutine == null)
            return;

        StopCoroutine(dropperCoroutine);
        dropperCoroutine = null;
    }

    IEnumerator DropPropAfterTime()
    {
        while (true)
        {
            Instantiate(productPrefab, productSpawnLocation.position, Quaternion.identity);
            yield return new WaitForSeconds(dropDelay);
        }
    }
}
