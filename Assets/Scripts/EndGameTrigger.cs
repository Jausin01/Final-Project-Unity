using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject endGameUI;

    [Header("Options")]
    [SerializeField] private bool lockPlayer = true;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null) return;

        triggered = true;

        ShowEndGame(player);
    }

    void ShowEndGame(PlayerController player)
    {
        Debug.Log("Game Completed!");

        if (endGameUI != null)
            endGameUI.SetActive(true);

        if (lockPlayer)
        {
            player.SetPlayerActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MusicManager.Instance.PlayEndGameMusic();
    }
}