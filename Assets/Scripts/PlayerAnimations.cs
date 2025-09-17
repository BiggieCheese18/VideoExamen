using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public SpriteRenderer spriteRenderer { get; private set; }
    private PlayerMovement playerMovement;
    public Sprite idleSprite;
    public Sprite jumpSprite;
    public Sprite slideSprite;
    public Animated runSprite;

    private void Awake()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void LateUpdate()
    {
        runSprite.enabled = playerMovement.running;

        if (playerMovement.isJumping)
        {
            spriteRenderer.sprite = jumpSprite;
        }
        else if (playerMovement.sliding)
        {
            spriteRenderer.sprite = slideSprite;
        }
        else if (!playerMovement.running)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
    private void OnEnable()
    {
        spriteRenderer.enabled = true;
    }
    private void OnDisable()
    {
        spriteRenderer.enabled = false;
        runSprite.enabled = false;
    }

}
