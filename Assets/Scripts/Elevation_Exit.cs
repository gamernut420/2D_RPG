using UnityEngine;

public class Elevation_Exit : MonoBehaviour
{
    private void Start()
    {
        foreach (Collider2D boundary in boundaryColliders)
            {
                boundary.enabled = false;
            }
    }
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            foreach (Collider2D mountain in mountainColliders)
            {
                mountain.enabled = true;
            }
            foreach (Collider2D boundary in boundaryColliders)
            {
                boundary.enabled = false;
            }
            Debug.Log("Player exited elevation area. Mountains enabled, boundaries disabled.");
        }

        collider.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 10;
    
    }
}
