using Unity.Netcode;
using UnityEngine;

public class NetworkConnection : MonoBehaviour
{
    public void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        Debug.Log("Start Host Called");
    }
    
    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        Debug.Log("Start Client Called");
    }
}
