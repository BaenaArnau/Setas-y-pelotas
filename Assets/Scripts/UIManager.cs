using Unity.Netcode;
using UnityEngine;

#nullable enable
public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject consPannel;
    [SerializeField] private GameObject waitPannel;
    [SerializeField] private GameObject gamenPannel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Show(null);
    }

    private void Show(bool? state)
    {
        switch (state)
        {
            case true:
                consPannel.SetActive(false);
                waitPannel.SetActive(false);
                gamenPannel.SetActive(true);
                break;
            case false:
                consPannel.SetActive(false);
                waitPannel.SetActive(true);
                gamenPannel.SetActive(false);
                break;
            case null:
                consPannel.SetActive(true);
                waitPannel.SetActive(false);
                gamenPannel.SetActive(false);
                break;
        }
    }

    public void HostButtonCallback()
    {
        NetworkManager.Singleton.StartHost();
        Show(false);
    }

    public void ClientButtonCallback()
    {
        NetworkManager.Singleton.StartClient();
        Show(false);
    }
}
