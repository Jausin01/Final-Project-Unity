using UnityEngine;

public class HealingZone : MonoBehaviour
{
    [SerializeField] private float healPerSecond = 20f;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioClip healTickClip;
    [SerializeField] private float healSoundInterval = 0.5f;

    private PlayerController playerInside;
    private float soundTimer;

    void Update()
    {
        if (playerInside == null)
            return;


        if (playerInside.IsFullHealth())
            return;

        float healAmount = healPerSecond * Time.deltaTime;

        if (healAmount > 0)
        {
            playerInside.Heal(healAmount);

            soundTimer += Time.deltaTime;

            if (soundTimer >= healSoundInterval)
            {
                AudioSource.PlayClipAtPoint(
                    healTickClip,
                    transform.position
                );

                soundTimer = 0f;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = other.GetComponent<PlayerController>();

        if (ambienceSource != null)
            ambienceSource.Play();

        MusicManager.Instance.EnterHealingZone();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = null;

        if (ambienceSource != null)
            ambienceSource.Stop();

        MusicManager.Instance.ExitHealingZone();
    }
}