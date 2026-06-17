using UnityEngine;

public class PlayerATB : ATBEntity
{
    private bool readyConsumed;

    protected override void OnATBReady()
    {
        Debug.Log("PLAYER READY");
        readyConsumed = false;
    }

    public bool CanAct()
    {
        return IsReady && !readyConsumed;
    }

    public void ConsumeAction()
    {
        if (!CanAct()) return;

        readyConsumed = true;
        ResetATB();
    }
}