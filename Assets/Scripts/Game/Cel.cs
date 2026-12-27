using UnityEngine;
using UnityEngine.SceneManagement;

public class Cel : MonoBehaviour
{
    public string kovetkezoPalya = "Level2";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            SceneManager.LoadScene(kovetkezoPalya);
        }
    }
}
