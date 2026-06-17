using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Slider bar;
    [SerializeField] private TextMeshProUGUI text;

    void Update()
    {
        float currentPercent = player.GetHealthPercent();

        bar.value = currentPercent;

        float currentHP = player.CurrentHealth;
        float maxHP = player.MaxHealth;

        text.text = $"{Mathf.CeilToInt(currentHP)} / {Mathf.CeilToInt(maxHP)}";
    }
}