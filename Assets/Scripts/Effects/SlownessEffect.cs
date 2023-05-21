using UnityEngine;

public class SlownessEffect : StatusEffect
{



    private PlayerMovement _playerMovement;

    public override void OnTick()
    {
        Debug.Log("Slowness tick");
    }

    public override void OnApply()
    {
        Debug.Log("Slowness apply");
        _playerMovement = target.GetComponent<PlayerMovement>();
        _playerMovement.runSpeed -= power;
    }

    public override void OnRemove()
    {
        Debug.Log("Slowness remove");
        _playerMovement.runSpeed += power;
    }
}