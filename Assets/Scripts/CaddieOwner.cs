using UnityEngine;

public class CaddieOwner : MonoBehaviour
{
    public int PlayerLayer { get; private set; }

    public void Initialize(int playerLayer)
    {
        PlayerLayer = playerLayer;
    }
}
