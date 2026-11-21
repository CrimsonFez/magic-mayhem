using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerPause : MonoBehaviour
{
    public PlayerController playerController;
    [SerializeField] private GameObject playerPause;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject initalPause;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private Slider mouseSensitivityScroll;
    [SerializeField] private TMP_Text mouseSensitivityText;
    void OnEsc()
    {
        playerPause.SetActive(PressedPause());
    }

    //Code for pressing pause:
    private bool PressedPause()
    {
        if (playerPause.activeSelf == true && settingsMenu.activeSelf == true)
        {
            playerController.ApplyMouseSensitivity();
            settingsMenu.SetActive(false);
            initalPause.SetActive(true);
        }
        if (playerPause.activeSelf == true && settingsMenu.activeSelf == false)
        { 
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            crosshair.SetActive(true);

            Debug.Log("Disabled Menu");
            return false;
        }
        if (playerPause.activeSelf == false)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            crosshair.SetActive(false);

            Debug.Log("Enabled Menu");
            return true;
        }
        return false; // this code will never run, it just prevents an error
    }
    public void OpenSettings()
    {
        initalPause.SetActive(false);
        settingsMenu.SetActive(true);
    }
    private void Update()
    {
     mouseSensitivityText.text = mouseSensitivityScroll.value.ToString("0.00");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}
