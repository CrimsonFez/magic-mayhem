using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerPause : MonoBehaviour
{
    [SerializeField] private GameObject playerPause;
    void OnEsc()
    {
        playerPause.SetActive(PressedPause());
    }

    //Code for pressing pause:
    private bool PressedPause()
    {
        if (playerPause.activeSelf == true)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            Debug.Log("Disabled Menu");
            return false;
        }
        if (playerPause.activeSelf == false)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log("Enabled Menu");
            return true;
        }
        return false; // this code will never run, it just prevents an error
    }
    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}
