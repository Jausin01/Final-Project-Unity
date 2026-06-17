using UnityEngine;
using UnityEngine.UI;

public class PlayerATBUI : MonoBehaviour
{
    [SerializeField] private PlayerATB atb;
    [SerializeField] private Slider bar;

    void Update()
    {
        if (atb == null || bar == null) return;

        bar.value = atb.CurrentValueNormalized;
        // Debug.Log(atb.CurrentValueNormalized);
    }

}