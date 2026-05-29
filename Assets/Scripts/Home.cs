using UnityEngine;

public class Home : MonoBehaviour
{
    public Transform player;
    public float winDistance = 1f;
    public UI winloseUI;

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= winDistance)
        {
            winloseUI.WinGame();
        }
    }
}
