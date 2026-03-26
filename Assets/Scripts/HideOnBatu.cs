using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro; // Jika kamu menggunakan TextMeshProUGUI

public class HideOnBatu : MonoBehaviour
{
    public Tilemap tilemap; // Drag & drop "hide" di Inspector
    public TextMeshProUGUI textPrompt; // UI Text yang digunakan
    private SpriteRenderer sprite;
    private CharacterMovement movement;

    private bool nearBatu = false;
    public bool isHidden = false;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponent<CharacterMovement>();

        if (textPrompt != null)
            textPrompt.gameObject.SetActive(false);
    }
    
    private void Update()
    {
        if (nearBatu && Input.GetKeyDown(KeyCode.E))
        {
            if (!isHidden)
            {
                // Sembunyi
                isHidden = true;
                movement.enabled = false;
                sprite.color = new Color(1, 1, 1, 0.5f);
                
                if (textPrompt != null)
                    textPrompt.text = "Tekan E untuk keluar";

                Debug.Log("Player sembunyi.");
            }
            else
            {
                // Keluar
                isHidden = false;
                movement.enabled = true;
                sprite.color = new Color(1, 1, 1, 1);
                
                if (textPrompt != null)
                    textPrompt.text = "Tekan E untuk sembunyi";

                Debug.Log("Player keluar.");
            }
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject == tilemap.gameObject && !isHidden)
        {
            nearBatu = true;
            if (textPrompt != null)
            {
                textPrompt.gameObject.SetActive(true);
                textPrompt.text = "Tekan E untuk sembunyi";
            }
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.gameObject == tilemap.gameObject && !isHidden)
        {
            nearBatu = false;
            if (textPrompt != null)
            {
                textPrompt.gameObject.SetActive(false);
            }
        }
    }
}
