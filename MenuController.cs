using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MenuController : MonoBehaviour
{
    public string gameSceneName = "level2";
    public TextMeshProUGUI menuTitleText;
    public Button firstSelectedButton;

    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (firstSelectedButton != null) firstSelectedButton.Select();
    }

    public void StartGame()
    {
        StartCoroutine(PlaySoundAndLoad());
    }

    private IEnumerator PlaySoundAndLoad()
    {
        float delay = GetClickSoundLength();

        yield return new WaitForSecondsRealtime(delay);

        Debug.Log("Loading scene: " + gameSceneName);
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitApplication()
    {
        StartCoroutine(PlaySoundAndQuit());
    }

    private IEnumerator PlaySoundAndQuit()
    {
        float delay = GetClickSoundLength();
        yield return new WaitForSecondsRealtime(delay);

        Debug.Log("Quitting game...");
        Application.Quit();
    }

    private float GetClickSoundLength()
    {
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            HorrorButtonFX fx = EventSystem.current.currentSelectedGameObject.GetComponent<HorrorButtonFX>();
            if (fx != null && fx.clickSound != null)
            {
                return fx.clickSound.length;
            }
        }
        return 0f;
    }
}