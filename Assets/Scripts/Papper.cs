using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Papper : MonoBehaviour
{
    public float interactRange = 2f;
    public Transform player;
    public GameObject textPanel;
    public GameObject interactionUI;

    private bool isInRange = false;
    private bool isTextShown = false;

    void Start()
    {
        interactionUI.SetActive(false);
        textPanel.SetActive(false);
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        bool previousRange = isInRange;
        isInRange = distance <= interactRange;

       
        if (!isInRange && previousRange)
        {
            if (isTextShown)
            {
                isTextShown = false;
                textPanel.SetActive(false);
            }

            interactionUI.SetActive(false);
            return;
        }

      
        if (isInRange && !isTextShown)
        {
            interactionUI.SetActive(true);
        }

       
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleText();
        }
    }

    void ToggleText()
    {
        isTextShown = !isTextShown;
        textPanel.SetActive(isTextShown);

       
        interactionUI.SetActive(isInRange && !isTextShown);
    }
}
