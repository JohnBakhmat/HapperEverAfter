using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerInteraction : MonoBehaviour
{

    [SerializeField] private InteractionUI interactionUI;
    [SerializeField] private Vector2 boxSize = new Vector2(0.1f, 1f);

    public bool isHidden;

    public void HideInteractionIcon()
    {
        interactionUI.isShown = false;
    }

    public void ShowInteractionIcon()
    {
        interactionUI.isShown = true;
    }



    private List<Interactable> interactables = new List<Interactable>();

    void TryInteract()
    {
        var hits = Physics2D.BoxCastAll(transform.position, boxSize, 0, Vector2.zero);


        if (hits.Length > 0)
        {
            var interactable = hits.Where(hit => hit.IsInteractable()).FirstOrDefault();
            if (interactable)
            {
                interactable.Interact(this);
            }
        }

    }

    public void Hide(Hideable where)
    {
        isHidden = true;
        gameObject.GetComponent<PlayerMovement>().enabled = false;
        gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
        transform.position = where.transform.position;
    }

    public void UnHide(Hideable where)
    {
        isHidden = false;
        this.gameObject.GetComponent<PlayerMovement>().enabled = true;
    }


    void Update()
    {

        if (Input.GetButtonDown("Interact"))
        {
            TryInteract();
        }
    }

}
