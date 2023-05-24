using UnityEngine;

public class Hideable : Interactable
{

    [SerializeField] Sprite hiddenSprite;
    [SerializeField] Sprite defaultSprite;
    [SerializeField] SpriteRenderer sr;
    private bool isPlayerInside;

    void Start()
    {
        if (!sr)
        {
            sr = this.GetComponent<SpriteRenderer>();
        }
    }


    protected override void Interact(PlayerInteraction caller)
    {
        if (!isPlayerInside)
        {
            caller.Hide(this);
            sr.sprite = hiddenSprite;

        }
        else
        {
            caller.UnHide(this);
            sr.sprite = defaultSprite;
        }


        isPlayerInside = !isPlayerInside;
    }
}
