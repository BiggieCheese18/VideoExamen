using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    private CapsuleCollider2D capsuleCollider;
    private SoundManager audioManager;
    public PlayerMovement movement { get; private set; }
    public animationDead deadAnimation { get; private set; }
    public PlayerAnimations smallAnimation;
    public PlayerAnimations bigAnimation;
    private PlayerAnimations activeAnimation;
    public bool isBig => bigAnimation.enabled;
    public bool isSmall => smallAnimation.enabled;
    public bool isDead => deadAnimation.enabled;
    public bool starpower { get; private set; }
    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        movement = GetComponent<PlayerMovement>();
        deadAnimation = GetComponent<animationDead>();
        activeAnimation = smallAnimation;
        audioManager = FindAnyObjectByType<SoundManager>();
    }
    public void Hit()
    {
        if (!isDead && !starpower)
        {
            if (isBig)
            {
                Shrink();
            }
            else
            {
                Dead();
            }
        }
    }
    private void Dead()
    {
        smallAnimation.enabled = false;
        bigAnimation.enabled = false;
        deadAnimation.enabled = true;
        Camera.main.GetComponent<AudioSource>().Pause();
        audioManager.indAudio(0, 1f);

        GameManager.Instance.resetLevel(3f);
    }

    public void Grow()
    {
        smallAnimation.enabled = false;
        bigAnimation.enabled = true;
        activeAnimation = bigAnimation;

        capsuleCollider.size = new Vector2(1f, 2f);
        capsuleCollider.offset = new Vector2(0f, 0.35f);
        audioManager.indAudio(1, 1f);

        StartCoroutine(scaleAnimation());
    }

    private void Shrink()
    {
        smallAnimation.enabled = true;
        bigAnimation.enabled = false;
        activeAnimation = smallAnimation;

        capsuleCollider.size = new Vector2(1f, 1f);
        capsuleCollider.offset = new Vector2(0f, -0.15f);

        StartCoroutine(scaleAnimation());
    }

    private IEnumerator scaleAnimation()
    {
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (Time.frameCount % 4 == 0)
            {
                smallAnimation.enabled = !smallAnimation.enabled;
                bigAnimation.enabled = !bigAnimation.enabled;
            }

            yield return null;
        }

        smallAnimation.enabled = false;
        bigAnimation.enabled = false;
        activeAnimation.enabled = true;
    }
    public void Starpower()
    {
        Camera.main.GetComponent<AudioSource>().Pause();
        StartCoroutine(StarpowerAnimation());
        audioManager.indAudio(4, 0.5f);
    }

    private IEnumerator StarpowerAnimation()
    {
        starpower = true;

        float elapsed = 0f;
        float duration = 10f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            if (Time.frameCount % 4 == 0)
            {
                activeAnimation.spriteRenderer.color = Random.ColorHSV(0f, 1f, 1f, 1f, 1f, 1f);
            }

            yield return null;
        }

        activeAnimation.spriteRenderer.color = Color.white;
        starpower = false;
    }
}
