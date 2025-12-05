using UnityEngine;
using UnityEngine.UI;

public class UISpriteAnimator : MonoBehaviour
{
    public Image targetImage;
    public Sprite[] frames;
    public float frameRate = 12f;

    private int frameIndex;
    private float timer;

    public bool IsPlaying { get; protected set; }

    public void Play(Sprite[] animationFrames)
    {
        frames = animationFrames;
        frameIndex = 0;
        timer = 0;
        IsPlaying = true;
        targetImage.sprite = frames[0];
    }

    void Update()
    {
        if (!IsPlaying || frames == null || frames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= 1f / frameRate)
        {
            frameIndex = (frameIndex + 1) % frames.Length;
            targetImage.sprite = frames[frameIndex];
            timer = 0f;
        }
    }
    public void Stop()
    {
        IsPlaying = false;
    }
}
