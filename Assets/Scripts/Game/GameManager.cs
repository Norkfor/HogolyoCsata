using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int celEllensegek = 6;

    public TextMeshProUGUI hudSzoveg;
    public GameObject gameOverPanel;
    public GameObject gyozelemPanel;

    private int legyozottEllensegek = 0;
    private Player player;

    void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
        gameOverPanel.SetActive(false);
        gyozelemPanel.SetActive(false);
        player = FindFirstObjectByType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Level1")
        {
            hudSzoveg.text = "Élet: " + player.health + "\nJuss el a zászlóig!";
        }
        else
        {
            hudSzoveg.text = "Élet: " + player.health + "\nLegyőzve: " + legyozottEllensegek + " / " + celEllensegek;
        }
    }

    public void EllensegLegyozve()
    {
        legyozottEllensegek++;
        if (legyozottEllensegek >= celEllensegek)
        {
            Gyozelem();
        }
    }

    public void JatekVege()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Gyozelem()
    {
        gyozelemPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Ujra()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Fomenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
