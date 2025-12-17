using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class PlayerGameFlow : MonoBehaviour
{
    private PlayerPhysics playerPhysics;
    private CameraLook cameraLook;
    public NavMeshAgent agent1, agent2, agent3;

    Transform player, enemy1, enemy2, enemy3;

    [Header("Menu UI Assignments")]
    public string mainMenuSceneName = "MainMenu";
    public GameObject universalMenuPanel;
    public TMPro.TextMeshProUGUI menuTitleText;
    public GameObject resumeButton;
    public GameObject exitToMenuButton;

    [Header("Lose Sequence Settings")]
    public Image bloodOverlay;
    public float loseDelay = 2.5f;
    public float shakeIntensity = 0.2f;
    public float killDistance = 2.7f;
    public float maxDetectionDistance = 100f;

    [Header("Audio")]
    public AudioClip winSound;
    public AudioClip deathSound;
    private AudioSource audioSource;

    [Header("Music Settings")]
    private AudioSource bgMusic;

    private bool isPaused = false;
    private bool isDead = false;

    public enum MenuState { Hidden, Paused, Win, Lose }
    public Button firstSelectedButton;

    void Awake()
    {
        bgMusic = GetComponent<AudioSource>();
    }

    void Start()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
        cameraLook = GetComponent<CameraLook>();

        player = GameObject.FindGameObjectWithTag("Player").transform;
        enemy1 = GameObject.FindGameObjectWithTag("Enemy1").transform;
        enemy2 = GameObject.FindGameObjectWithTag("Enemy2").transform;
        enemy3 = GameObject.FindGameObjectWithTag("Enemy3").transform;

        if (enemy1 != null) agent1 = enemy1.GetComponent<NavMeshAgent>();
        if (enemy2 != null) agent2 = enemy2.GetComponent<NavMeshAgent>();
        if (enemy3 != null) agent3 = enemy3.GetComponent<NavMeshAgent>();

        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (universalMenuPanel != null) universalMenuPanel.SetActive(false);
        if (bloodOverlay != null) bloodOverlay.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else if (!universalMenuPanel.activeSelf)
            {
                ShowMenu(MenuState.Paused, Color.yellow);
            }
        }

        float distanceToPlayer1 = Vector3.Distance(enemy1.position, player.position);
        float distanceToPlayer2 = Vector3.Distance(enemy2.position, player.position);
        float distanceToPlayer3 = Vector3.Distance(enemy3.position, player.position);

        float minDistance = Mathf.Min(distanceToPlayer1, Mathf.Min(distanceToPlayer2, distanceToPlayer3));

        float closeness = 1.0f - Mathf.Clamp01(minDistance / maxDetectionDistance);

        bgMusic.volume = Mathf.Lerp(0.01f, 1.0f, closeness);

        if (minDistance <= killDistance)
        {
            if (minDistance == distanceToPlayer1)
            {
                TriggerLoseSequence(enemy1, agent1);
            }
            else if (minDistance == distanceToPlayer2)
            {
                TriggerLoseSequence(enemy2, agent2);
            }
            else if (minDistance == distanceToPlayer3)
            {
                TriggerLoseSequence(enemy3, agent3);
            }
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Home"))
        {
            StartCoroutine(HandleWinCondition());
        }
    }

    private IEnumerator HandleWinCondition()
    {
        if (agent1 != null) agent1.isStopped = true;
        if (agent2 != null) agent2.isStopped = true;
        if (agent3 != null) agent3.isStopped = true;


        if (playerPhysics != null) playerPhysics.canMove = false;

        bgMusic.Stop();

        if (audioSource != null && winSound != null)
        {
            audioSource.PlayOneShot(winSound);
        }

        float delay = GetSoundLength(winSound);

        yield return new WaitForSeconds(delay);

        ShowMenu(MenuState.Win, Color.green);
    }

    private float GetSoundLength(AudioClip sound)
    {
        if (sound != null)
        {
            return sound.length;
        }
        return 0f;
    }

    public void TriggerLoseSequence(Transform enemy, NavMeshAgent agent)
    {
        if (isDead) return;
        isDead = true;

        if (agent1 != null)
        {
            agent1.isStopped = true;
            agent1.ResetPath();
        }
        if (agent2 != null)
        {
            agent2.isStopped = true;
            agent2.ResetPath();
        }
        if (agent3 != null)
        {
            agent3.isStopped = true;
            agent3.ResetPath();
        }

        StartCoroutine(LoseRoutine(enemy, agent));
    }

    private IEnumerator LoseRoutine(Transform enemy, NavMeshAgent agent)
    {
        if (playerPhysics != null) playerPhysics.canMove = false;

        float timer = 0;
        Vector3 originalCamPos = Camera.main.transform.localPosition;

        if (bloodOverlay != null) bloodOverlay.gameObject.SetActive(true);

        bgMusic.Stop();

        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        while (timer < loseDelay)
        {
            timer += Time.deltaTime;
            float progress = timer / loseDelay;

            Camera.main.transform.localPosition = originalCamPos + Random.insideUnitSphere * shakeIntensity;

            if (bloodOverlay != null)
            {
                Color c = bloodOverlay.color;
                c.a = Mathf.Lerp(0, 0.7f, progress);
                bloodOverlay.color = c;
            }

            if (enemy != null && cameraLook != null)
            {
                Camera.main.transform.LookAt(enemy.position + new Vector3(0, 5f, 0));
            }

            yield return null;
        }

        float remainingDelay = Mathf.Max(loseDelay - GetSoundLength(deathSound), 0f);
        yield return new WaitForSeconds(remainingDelay);

        bloodOverlay.gameObject.SetActive(false);
        Camera.main.transform.localPosition = originalCamPos;
        ShowMenu(MenuState.Lose, Color.red);
    }

    public void ShowMenu(MenuState state, Color titleColor)
    {
        if (resumeButton != null) resumeButton.SetActive(false);
        if (exitToMenuButton != null) exitToMenuButton.SetActive(false);

        bool shouldShow = (state != MenuState.Hidden);
        if (universalMenuPanel != null) universalMenuPanel.SetActive(shouldShow);
        isPaused = shouldShow;

        if (shouldShow)
        {
            Time.timeScale = 0f;
            if (playerPhysics != null) playerPhysics.canMove = false;
            if (cameraLook != null) cameraLook.canLook = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (menuTitleText != null)
            {
                menuTitleText.color = titleColor;
                menuTitleText.text = state == MenuState.Paused ? "GAME PAUSED" :
                                     state == MenuState.Win ? "YOU WIN!" : "YOU LOST";
            }

            GameObject buttonToSelect = null;

            if (state == MenuState.Paused)
            {
                if (resumeButton != null)
                {
                    resumeButton.SetActive(true);
                    buttonToSelect = resumeButton;
                }
            }

            if (exitToMenuButton != null)
            {
                exitToMenuButton.SetActive(true);
                if (buttonToSelect == null) buttonToSelect = exitToMenuButton;
            }

            if (buttonToSelect != null)
            {
                Button btn = buttonToSelect.GetComponent<Button>();
                if (btn != null) btn.Select();
            }
        }
        else
        {
            Time.timeScale = 1f;
            if (playerPhysics != null) playerPhysics.canMove = true;
            if (cameraLook != null) cameraLook.canLook = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ResumeGame()
    {
        StartCoroutine(ResumeRoutine());
    }

    private IEnumerator ResumeRoutine()
    {
        HorrorButtonFX fx = resumeButton.GetComponent<HorrorButtonFX>();

        if (fx != null && fx.clickSound != null)
        {
            yield return new WaitForSecondsRealtime(fx.clickSound.length);
        }

        ShowMenu(MenuState.Hidden, Color.white);
    }

    public void ExitToMenu()
    {
        StartCoroutine(ExitRoutine());
    }

    private IEnumerator ExitRoutine()
    {
        Time.timeScale = 1f;

        HorrorButtonFX fx = exitToMenuButton.GetComponent<HorrorButtonFX>();
        if (fx != null && fx.clickSound != null)
        {
            yield return new WaitForSecondsRealtime(fx.clickSound.length);
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}