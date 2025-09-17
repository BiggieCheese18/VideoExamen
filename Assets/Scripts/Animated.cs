using UnityEngine;

public class Animated : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 1f / 6f;

    private SpriteRenderer spriteRenderer;
    private int currentFrame;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        InvokeRepeating(nameof(NextFrame), framesPerSecond, framesPerSecond);
    }
    private void OnDisable()
    {
        CancelInvoke();
    }
    private void NextFrame()
    {
        currentFrame++;
        if (currentFrame >= frames.Length)
        {
            currentFrame = 0;
        }
        if (currentFrame >= 0 && currentFrame < frames.Length)
        {
            spriteRenderer.sprite = frames[currentFrame];
        }
    }
}
