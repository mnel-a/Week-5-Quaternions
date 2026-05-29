using UnityEngine;

public class UI : MonoBehaviour
{
    public GameObject winUI;
    public GameObject loseUI;
    private bool gameEnded;

    void Start()
    {
        winUI.SetActive(false);
        loseUI.SetActive(false);
    }

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        winUI.SetActive(true);

        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        loseUI.SetActive(true);

        Time.timeScale = 0f;
    }
}
