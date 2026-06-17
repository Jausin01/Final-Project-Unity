using UnityEngine;

public class CombatFeedbackSystem : MonoBehaviour
{
    public static CombatFeedbackSystem Instance;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;

    [Header("Player")]
    [SerializeField] private AudioClip meleeHitClip;
    [SerializeField] private AudioClip rangedHitClip;
    [SerializeField] private AudioClip missClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip playerDeathClip;

    [Header("Enemy")]
    [SerializeField] private AudioClip enemyAttackClip;
    [SerializeField] private AudioClip enemyDeathClip;
    [SerializeField] private AudioClip enemyGotHit;
    void Awake()
    {
        Instance = this;
    }

    public void PlayerDamaged()
    {
        if (playerHitClip == null)
            return;

        Play(playerHitClip);

    }

    public void PlayerDied()
    {
        if (playerDeathClip == null) return;
        Play(playerDeathClip);

    }
    public void PlayEnemyAttack(EnemyBase enemy)
    {
        EnemyAudio audio = enemy.GetComponent<EnemyAudio>();

        if (audio == null) return;

        Play(audio.attackClip);
    }

    public void EnemyDied(EnemyBase enemy)
    {
        EnemyAudio audio = enemy.GetComponent<EnemyAudio>();

        if (audio != null && audio.deathClip != null)
            Play(audio.deathClip);
        else
            Play(enemyDeathClip);
    }

    public void EnemyHit(EnemyBase enemy)
    {
        EnemyAudio audio = enemy.GetComponent<EnemyAudio>();

        if (audio != null && audio.hitClip != null)
        {
            Play(audio.hitClip);
        }
    }

    public void PlayerHit(PlayerActionType type)
    {
        switch (type)
        {
            case PlayerActionType.Melee:
                Play(meleeHitClip);
                break;

            case PlayerActionType.Ranged:
                Play(rangedHitClip);
                break;

            default:
                Play(rangedHitClip);
                break;
        }
    }

    public void PlayerMiss()
    {
        Play(missClip);
    }

    void Play(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}