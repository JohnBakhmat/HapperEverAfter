using UnityEngine;

public class PlayerStealth : MonoBehaviour
{
    private bool isStealth = false;

    public bool IsStealth
    {
        get { return isStealth; }
    }

    public void OnLost()
    {
        isStealth = true;
    }

    public void OnFound()
    {
        isStealth = false;
    }
}
