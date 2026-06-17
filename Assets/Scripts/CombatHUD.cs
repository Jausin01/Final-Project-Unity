using UnityEngine;

public class CombatHUD : MonoBehaviour
{
    public static CombatHUD Instance;

    [SerializeField] private GameObject root;

    void Awake()
    {
        Instance = this;
        root.SetActive(false);
    }

    public void Show()
    {
        root.SetActive(true);
    }

    public void Hide()
    {
        root.SetActive(false);
    }
}
