using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalTeleport : MonoBehaviour
{
    public GameObject teleportButton;
    public GameObject dialog;
    public string arenaScene;   

    void Start()
    {
        teleportButton.SetActive(false);
        dialog.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            teleportButton.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        teleportButton.SetActive(false);
        dialog.SetActive(false);
    }
    public void OpenDialog()
    {
        teleportButton.SetActive(false);
        dialog.SetActive(true);
    }

    public void Yes()
    {
        SceneManager.LoadScene(arenaScene);
    }

    public void No()
    {
        dialog.SetActive(false);
        teleportButton.SetActive(true);
    }
}
