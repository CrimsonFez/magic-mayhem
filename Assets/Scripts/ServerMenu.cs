using PurrNet;
using PurrNet.Transports;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerMenu : MonoBehaviour
{
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private TMP_InputField ipInput;
    [SerializeField] private TMP_InputField portInput;

    private void Awake()
    {
        hostButton.onClick.AddListener(Host);
        joinButton.onClick.AddListener(Join);
    }

    private void Host()
    {
        networkManager.StartServer();
        networkManager.StartClient();


        // todo: go to map selection
        menuPanel.SetActive(false);
        networkManager.sceneModule.LoadSceneAsync("Librarium");
    }

    private void Join()
    {
        var udp = (UDPTransport)networkManager.transport;
        udp.address = ipInput.text.Trim();

        if (ushort.TryParse(portInput.text, out var port))
            udp.serverPort = port;

        networkManager.StartClient();
    }

    private void OnDestroy()
    {
        hostButton.onClick.RemoveListener(Host);
        joinButton.onClick.RemoveListener(Join);
    }

    private void OnEnable()
    {
        networkManager.onClientConnectionState += OnClientState;
    }

    private void OnDisable()
    {
        networkManager.onClientConnectionState -= OnClientState;
    }

    private void OnClientState(ConnectionState state)
    {
        Debug.Log($"[{name}] Client State: {state}");
        switch (state)
        {
            case ConnectionState.Connected:
                menuPanel.SetActive(false);
                break;
            case ConnectionState.Disconnected:
                menuPanel.SetActive(true);
                break;
        }
    }
}
