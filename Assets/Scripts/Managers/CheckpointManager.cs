using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    private Vector3 lastCheckpointPosition;
    private Checkpoint currentCheckpoint;
    private EnemyBase lastKillerEnemy;

    void Awake()
    {
        Instance = this;
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (currentCheckpoint == checkpoint)
            return;

        currentCheckpoint = checkpoint;
        lastCheckpointPosition = checkpoint.transform.position;

        Debug.Log("New checkpoint set!");
    }

    public Vector3 GetCheckpoint()
    {
        return lastCheckpointPosition;
    }

    public void SetLastKiller(EnemyBase enemy)
    {
        lastKillerEnemy = enemy;
    }

    public EnemyBase GetLastKiller()
    {
        return lastKillerEnemy;
    }
}