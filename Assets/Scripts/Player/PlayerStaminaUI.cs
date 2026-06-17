using UnityEngine;
using UnityEngine.UI;

public class PlayerStaminaUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Slider slider;

    void Update()
    {
        slider.value = player.GetStaminaPercent();
    }
}