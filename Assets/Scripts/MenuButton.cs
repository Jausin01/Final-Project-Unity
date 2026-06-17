using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum ButtonAction
    {
        LoadScene,
        QuitGame
    }

    [Header("Button Action")]
    [SerializeField] private ButtonAction action;

    [Header("Scene Settings")]
    [SerializeField] private string sceneToLoad;

    [Header("Text")]
    [SerializeField] private TMP_Text buttonText;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.black;
    [SerializeField] private Color hoverColor = Color.red;

    private void Start()
    {
        if (buttonText != null)
            buttonText.color = normalColor;
    }

    public void Execute()
    {
        switch (action)
        {
            case ButtonAction.LoadScene:
                if (!string.IsNullOrEmpty(sceneToLoad))
                {
                    SceneManager.LoadScene(sceneToLoad);
                }
                else
                {
                    Debug.LogWarning($"{name}: Scene To Load is empty.");
                }
                break;

            case ButtonAction.QuitGame:
                QuitGame();
                break;
        }
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonText != null)
            buttonText.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonText != null)
            buttonText.color = normalColor;
    }
}