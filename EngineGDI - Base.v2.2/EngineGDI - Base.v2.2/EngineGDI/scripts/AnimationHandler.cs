using EngineGDI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;

public class AnimationHandler : TextureHandler
{
    //root folder for this object's animations
    public string Animations { get; set; }
    //Since this script calls update Texture within itself it needs to store its transform
    //it is redundant for a static texture to save its own transform as it wont be self updating
    private Transform transform;
    //controls the animation playback
    private bool animationLooping;
    private bool animationActive;
    private float animationDelay;
    //controls the sprites being used
    private float delayTimer;
    public string currentAnimation;
    public int currentAnimationI;
    public Queue<string> spriteQueue;

    public AnimationHandler(Transform inputTransform, string animationFolder) : base(inputTransform, animationFolder + "/base/frame_000.png")
    {
        delayTimer = 0;
        transform = inputTransform;
        Animations = animationFolder;
        animationActive = false;
        spriteQueue = new Queue<string>();
    }
    private string LoadAnimationFrame(int i, string animationName)
    {
        string filePrefix;
        if (i < 10) filePrefix = "/frame_00";
        else if (i < 100) filePrefix = "/frame_0";
        else filePrefix = "/frame_";
        return Animations + "/" + animationName + filePrefix + i.ToString() + ".png";
    }

    public void Load(string animationName, int animationLength, float animationDelay, bool isLooping)
    {
        spriteQueue.Clear();
        animationLooping = isLooping;
        // standard practice for gif animations is programming delay in between frames by hundreth of a second 
        // an animation playing at animationDelay = 1 will run at 100fps, delay = 4; 25fps, delay = 10; 10 fps
        this.animationDelay = animationDelay * 0.01f;
        for (int i = 0; i < animationLength; i++)
        {
            string loadedFrame = LoadAnimationFrame(i, animationName);
            spriteQueue.Enqueue(loadedFrame);
        }
    }
    public override void UpdateDimensions(Transform transform)
    {
        //the stored transform needs to be kept up to date with the rest of the sprite
        //so we append the normal update dimension function to update its transform
        base.UpdateDimensions(transform);
        transform = this.transform;
    }
    public override void Draw()
    {
        delayTimer += Program.deltaTime;
        if (spriteQueue.Count > 0 && animationActive && delayTimer > animationDelay)
        {
            delayTimer = 0;
            string currentFrame = spriteQueue.Dequeue();
            if (animationLooping) spriteQueue.Enqueue(currentFrame);
            UpdateTexture(currentFrame, transform);
        }
        if (spriteQueue.Count == 0) animationActive = false;
        base.Draw();
    }
    public void Play()
    {
        animationActive = true;
    }
    public void Pause()
    {
        animationActive = false;
    }
}
