using UnityEngine;
using UnityEngine.SceneManagement;

public class ContolBugs : MonoBehaviour
{

    float timer;
    void Update()
    {
        if (GetComponentsInChildren<Давить>().Length > 20)
        {
            SceneManager.LoadScene("end1");
            Debug.Log("перенас");
        }
        if (GetComponentsInChildren<Давить>().Length < 1)
        {
            SceneManager.LoadScene("end2");
            Debug.Log("нет жуков");
        }
        timer += Time.deltaTime;
        if (timer > 600)
        {
            SceneManager.LoadScene("end3");
            timer = 0;
        }
    }
}
