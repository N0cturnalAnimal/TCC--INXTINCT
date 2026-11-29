
using UnityEngine;

public class HouseLightTrigger : MonoBehaviour
{
    public GameObject darkLight;
    public GameObject litLight;

    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player"))
            return;

        darkLight.SetActive(false);
        litLight.SetActive(true);

        activated = true;
    }
}
