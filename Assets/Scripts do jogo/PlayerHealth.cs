using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida do jogador")]
    public int maxHealth = 3;
    public int currentHealth = 3;

    [Header("Rostos do HUD")]
    public Image faceImage;

    public Sprite healthyFace;
    public Sprite hurtFace;
    public Sprite criticalFace;
    public Sprite deadFace;

    [Header("Imunidade")]
    public float immunityDuration = 3f;

    private float nextDamageTime = 0f;
    private bool isDead = false;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public MonoBehaviour firstPersonController;

    void Start()
    {
        currentHealth = maxHealth;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateFace();
    }

    public void TakeDamage()
    {
        // Não recebe dano se já morreu.
        if (isDead)
        {
            return;
        }

        // Ainda está protegido pela imunidade?
        if (Time.time < nextDamageTime)
        {
            return;
        }

        // Perde um ponto de vida.
        currentHealth--;

        // Começa a imunidade de 3 segundos.
        nextDamageTime = Time.time + immunityDuration;

        UpdateFace();

        Debug.Log("Vida atual: " + currentHealth);

        // Verifica se o jogador morreu.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateFace()
    {
        if (faceImage == null)
        {
            return;
        }

        if (currentHealth >= 3)
        {
            faceImage.sprite = healthyFace;
        }
        else if (currentHealth == 2)
        {
            faceImage.sprite = hurtFace;
        }
        else if (currentHealth == 1)
        {
            faceImage.sprite = criticalFace;
        }
        else
        {
            faceImage.sprite = deadFace;
        }
    }

    void Die()
    {
        isDead = true;

        currentHealth = 0;
        UpdateFace();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (firstPersonController != null)
        {
            firstPersonController.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("Game Over!");
    }

public void RestartGame()
{
    Time.timeScale = 1f;

    SceneManager.LoadScene(
        SceneManager.GetActiveScene().buildIndex
    );
}

}
