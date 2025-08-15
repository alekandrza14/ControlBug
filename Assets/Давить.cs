using UnityEngine;

public class Давить : MonoBehaviour
{
    float timer;
    public GameObject grid;
    void Update()
    {
        timer += Time.deltaTime*Random.Range(1,3);
        if (timer>10)
        {
            Instantiate(gameObject, grid.transform);
            timer = 0;
        }

    }
    public void brum()
    {
        Destroy(gameObject);
    }
}
