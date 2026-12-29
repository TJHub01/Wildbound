using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimalAnimation : MonoBehaviour
{
    [Header("Animation Frames")]
    public Sprite[] animationFrames;

    [Header("Animation Settings")]
    public float framesPerSecond = 4f;

    private SpriteRenderer spriteRenderer;
    private int currentFrame = 0;
    private float timer = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        currentFrame = 0;
        timer = 0f;
    }

    private void Start()
    {
        if (animationFrames.Length > 0)
        {
            spriteRenderer.sprite = animationFrames[0];
        }
    }

    private void Update()
    {
        if (animationFrames.Length == 0)
            return;

        if (framesPerSecond <= 0f)
            return;

        timer += Time.deltaTime;

        float frameDuration = 1f / framesPerSecond;

        if (timer >= frameDuration)
        {
            timer -= frameDuration;

            currentFrame++;

            if (currentFrame >= animationFrames.Length)
            {
                currentFrame = 0;
            }

            spriteRenderer.sprite =
                animationFrames[currentFrame];
        }
    }
}