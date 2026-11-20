using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject serverMenu;


    public void PlayGame()
    {
        menu.SetActive(false);
        serverMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}
