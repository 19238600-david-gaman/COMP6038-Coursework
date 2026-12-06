using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject navbar, navbarListening, navbarPaused;
    public GameObject captionLine, statusChip, pausedChip, connectionChip, connectionCard;

    void Start() { ShowStart(); }

    void HideAll()
    {
        navbar.SetActive(false);
        navbarListening.SetActive(false);
        navbarPaused.SetActive(false);
        captionLine.SetActive(false);
        statusChip.SetActive(false);
        pausedChip.SetActive(false);
        connectionChip.SetActive(false);
        connectionCard.SetActive(false);
    }

    public void ShowStart()
    {
        HideAll();
        navbar.SetActive(true);
    }

    public void ShowListening()
    {
        HideAll();
        navbarListening.SetActive(true);
        captionLine.SetActive(true);
        statusChip.SetActive(true);
    }

    public void ShowPaused()
    {
        HideAll();
        navbarPaused.SetActive(true);
        pausedChip.SetActive(true);
    }

    public void ShowConnectionError()
    {
        HideAll();
        navbarPaused.SetActive(true);
        connectionChip.SetActive(true);
        connectionCard.SetActive(true);
    }
}