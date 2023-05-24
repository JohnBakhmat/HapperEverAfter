using UnityEngine;
using System.Linq;

public class PlayerInteraction : MonoBehaviour
{

    [SerializeField] private InteractionUI interactionUI;
    [SerializeField] private Vector2 boxSize = new Vector2(0.1f, 1f);

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private PlayerShadow shadow;
    [SerializeField] private Rigidbody2D rb;


    private bool isHidden;

    public bool IsHidden { get => isHidden; }

    public void HideInteractionIcon()
    {
        interactionUI.isShown = false;
    }

    public void ShowInteractionIcon()
    {
        interactionUI.isShown = true;
    }


    void TryInteract() {
        var hits = new RaycastHit2D[10];
        Physics2D.BoxCastNonAlloc(transform.position, boxSize, 0, Vector2.zero, hits);
        if (hits.Length > 0)
        {
            var interactable = hits.FirstOrDefault(hit => hit.IsInteractable());
            if (interactable)
            {
                // changable in extensions
                interactable.Interact(this);
            }
        }
    }

    public void Hide(Hideable where)
    {
        isHidden = true;
        playerMovement.enabled = false;
        spriteRenderer.enabled = false;
        shadow.SetActive(false);

        rb.velocity = new Vector2(0, 0);

        var curPos = transform.position;
        var targetPos = where.transform.position;
        transform.position = new Vector3(targetPos.x, curPos.y, targetPos.z);
    }

    public void UnHide(Hideable where)
    {
        isHidden = false;
        playerMovement.enabled = true;
        spriteRenderer.enabled = true;
        shadow.SetActive(true);
    }


    void Update()
    {

        if (Input.GetButtonDown("Interact"))
        {
            TryInteract();
        }
    }

}
