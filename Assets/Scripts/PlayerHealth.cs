using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Image[] hearts; // Array untuk menyimpan gambar hati
    public GameObject jumpscarePanel; // Panel untuk jumpscare
    public GameObject gameOverPanel; // Panel untuk game over
    public Transform respawnPoint; // Titik awal respawn jika belum checkpoint
    public AudioClip jumpscareSound; // Musik jumpscare
    public AudioSource audioSource; // Audio source untuk memainkan suara
    public float jumpscareDuration = 5f; // Durasi jumpscare

    private CharacterMovement characterMovement;
    private int currentHealth; // Jumlah nyawa saat ini
    private Transform checkpoint; // Titik checkpoint

    void Start()
    {
        currentHealth = hearts.Length;
        jumpscarePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        checkpoint = null;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                Debug.LogWarning("AudioSource tidak terpasang pada Player!");
        }

        characterMovement = GetComponent<CharacterMovement>();
        if (characterMovement == null)
            Debug.LogWarning("CharacterMovement script tidak ditemukan pada Player!");

        transform.position = respawnPoint.position;
    }

    public void TakeDamage()
    {
        currentHealth--;
        UpdateHeartsUI();
        Debug.Log("Player took damage. Current Health: " + currentHealth);

        if (currentHealth > 0)
        {
            StartCoroutine(TriggerJumpscare());
        }
        else
        {
            GameOver();
        }
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < currentHealth;
        }
    }

    private IEnumerator TriggerJumpscare()
    {
        if (characterMovement != null)
            characterMovement.enabled = false;  // Disable movement saat jumpscare

        jumpscarePanel.SetActive(true);

        if (jumpscareSound != null)
            audioSource.PlayOneShot(jumpscareSound);

        yield return new WaitForSeconds(jumpscareDuration);

        jumpscarePanel.SetActive(false);

        if (characterMovement != null)
            characterMovement.enabled = true;   // Enable movement kembali

        if (checkpoint != null)
            transform.position = checkpoint.position;
        else
            transform.position = respawnPoint.position;

        TriggerAmbacong triggerAmbacong = FindObjectOfType<TriggerAmbacong>();
        if (triggerAmbacong != null)
            triggerAmbacong.ResetAmbacong();
    }

    private void GameOver()
    {
        Debug.Log("Game Over");
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        if (newCheckpoint != null)
        {
            checkpoint = newCheckpoint;
            Debug.Log("Checkpoint set at: " + checkpoint.position);
        }
        else
        {
            Debug.LogWarning("Invalid checkpoint passed to SetCheckpoint.");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
