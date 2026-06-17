using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private AudioSource musicSource;

    [Header("Default")]
    [SerializeField] private AudioClip explorationMusic;
    [SerializeField] private AudioClip defaultCombatMusic;
    [SerializeField] private AudioClip healingZoneMusic;

    [Header("Special")]
    [SerializeField] private AudioClip endGameMusic;
    private enum MusicState
    {
        Exploration,
        Combat,
        Healing
    }

    private MusicState currentState;

    private EnemyBase currentEnemy;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PlayExplorationMusic();
    }

    public void PlayEndGameMusic()
    {
        currentState = MusicState.Exploration;
        currentEnemy = null;

        Play(endGameMusic);
    }
    public void PlayExplorationMusic()
    {
        currentState = MusicState.Exploration;
        currentEnemy = null;

        Play(explorationMusic);
    }

    public void PlayCombatMusic(EnemyBase enemy)
    {
        currentState = MusicState.Combat;
        currentEnemy = enemy;

        EnemyAudio audio = enemy.GetComponent<EnemyAudio>();

        if (audio != null && audio.combatMusic != null)
            Play(audio.combatMusic);
        else
            Play(defaultCombatMusic);
    }


    public void EnterHealingZone()
    {
        Play(healingZoneMusic, 0.5f);
    }

    public void ExitHealingZone()
    {
        RestoreCurrentMusic();
    }


    private void RestoreCurrentMusic()
    {
        switch (currentState)
        {
            case MusicState.Combat:
                PlayCombatMusic(currentEnemy);
                break;

            case MusicState.Exploration:
            default:
                PlayExplorationMusic();
                break;
        }
    }

    void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        if (musicSource.clip == clip) return;

        musicSource.volume = volume;
        musicSource.clip = clip;
        musicSource.Play();
    }
}