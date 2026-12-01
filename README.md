
## Final Video
https://github.com/user-attachments/assets/1c5d1421-4584-4f98-b0a0-ae40302be541

## Makehuman Gigachad Character
For this project, I created a humanoid Gigachad-style character using MakeHuman. MakeHuman is a 3D character creation tool that allows users to customise human models, including their body shape, facial features, proportions and appearance. Once the character was created, I exported it so that I could import it into Blender for further development. This character was used as the main model for my animation project in Unity.
<img width="1912" height="1000" alt="Screenshot 2026-11-24 134215" src="https://github.com/user-attachments/assets/55468026-b53a-407d-8871-a6f11888544a" />

## Blender Armature
An armature is a skeleton used to control and animate a 3D character. In Blender, I created an armature and connected it to my Gigachad character using a process called rigging. The armature contains bones that represent different body parts, such as the arms, legs, spine and head. By connecting the character's mesh to the skeleton using automatic weights, the bones can control the movement and deformation of the character. This allowed me to create different animations that could later be imported into Unity.
<img width="1911" height="1029" alt="Screenshot 2026-11-24 133931" src="https://github.com/user-attachments/assets/e15d6296-5e1e-4adc-87de-8f0d860f45aa" />

## Blender Animation
After creating the armature, I used Blender to create animations for my character. I used keyframes to define different poses and movements over time. By moving the character's bones and inserting keyframes, I was able to create animations such as idle, walking, running and other character actions. These animations were then exported from Blender as FBX files so they could be imported and used in Unity.

## Flexing Animation
<img width="1903" height="1009" alt="Screenshot 2026-11-24 133858" src="https://github.com/user-attachments/assets/03f6611d-3bc1-4439-b9c8-2ee6ef7d32e7" />

## Esulation Animation
<img width="1903" height="980" alt="Screenshot 2026-11-24 133841" src="https://github.com/user-attachments/assets/f0bd1fda-34bc-4055-9dab-58f519a0dfec" />

## Unity Animation State Machiene (ASM)
In Unity, I created an Animation State Machine using the Animator Controller. An Animation State Machine allows a character to switch between different animations depending on specific conditions or player input. I created different animation states, including idle, walking, running, jumping, falling, flexing and celebration. I also added parameters such as Booleans and Triggers to control transitions between animations. This allowed the character to respond to keyboard inputs and smoothly switch between different actions.
<img width="1918" height="988" alt="Screenshot 2026-11-23 141624" src="https://github.com/user-attachments/assets/0d9af132-3276-40b1-8a94-c07fe7a83f4f" />

## Unity Blend Tree
I used a Blend Tree in Unity to combine multiple movement animations into one system. The Blend Tree allows animations to transition smoothly based on a parameter, such as movement speed. For example, when the Speed parameter is 0, the character plays the idle animation. As the speed increases, the character transitions into walking and then running. This creates more natural movement because the character does not need to switch abruptly between separate animation states.
<img width="1919" height="1011" alt="Screenshot 2026-12-01 184608" src="https://github.com/user-attachments/assets/121cff73-81e6-40c2-8a98-38f2a2510c91" />

## Unity Ragdoll System
For this project, I implemented a ragdoll system in Unity that allows my Gigachad character to transition from normal animated movement into physics-based movement. I used Unity's Rigidbody components, colliders and joints to create a realistic ragdoll effect. Each body part, such as the head, arms, legs and torso, has physics components that allow it to move independently when ragdoll mode is activated.
I created a RagdollController script to manage the transition between animation and physics. When the player activates the ragdoll using the R key, the Animator is disabled and the ragdoll Rigidbody components become active. At the same time, the CharacterController and ThirdPersonController are disabled to prevent them from interfering with the physics simulation.
The system also allows the player to switch between animated movement and ragdoll mode. When ragdoll mode is deactivated, the Rigidbody components return to being kinematic, the colliders are disabled, and the Animator and player movement controls are restored.

This makes the character capable of switching between normal animation and realistic physics-based reactions.
<img width="1917" height="1009" alt="Screenshot 2026-12-01 192745" src="https://github.com/user-attachments/assets/2de2d743-02de-474e-b2b6-705de295bc16" />

1. OnRagdoll() method
public void OnRagdoll()
{
    animator.SetTrigger("R key");
    ActivateRagdoll();
    print("Ragdoll ON!");
}

This method is called when the player activates the ragdoll action.
- SetTrigger("R key") activates the corresponding Animator trigger.
- ActivateRagdoll() switches the character into or out of ragdoll mode.
- print() displays a message in Unity's Console to confirm that the function was called.


2. ActivateRagdoll() method
This is the main method responsible for switching between animation and physics.
public void ActivateRagdoll()
{
    if (isRagdoll == false)
    {
        isRagdoll = true;
        animator.enabled = false;
        SetRagdoll(true);
    }
    else
    {
        isRagdoll = false;
        animator.enabled = true;
        SetRagdoll(false);
    }
}

It checks whether ragdoll mode is currently active.
- If it is inactive, the method activates ragdoll physics and disables the Animator.
- If it is already active, the method restores the animation system and disables ragdoll physics.
This allows the player to toggle between the two modes.


3. SetRagdoll() method
This method controls the physics components of the character.
void SetRagdoll(bool enabled)
{
    foreach (Rigidbody rb in ragdollBodies)
    {
        rb.isKinematic = !enabled;

        if(enabled)
        {
            rb.linearVelocity = characterController.velocity;
        }
    }
}
[Uploading RagdollController.cs…]()
using StarterAssets;
using UnityEngine;
using UnityEngine.Audio;
public class RagdollController : MonoBehaviour
{
    public Animator animator;

    private CharacterController characterController;

    public ThirdPersonController thirdPersonController;
    public Rigidbody[] ragdollBodies;
    public Collider[] ragdollColliders;
    public AudioSource audioSource;
    public AudioClip ragdollSound;

    private bool isRagdoll = false;

    void Start()
    {
        characterController = gameObject.GetComponent<CharacterController>();
        SetRagdoll(false);
    }

    void Update()
    {
        
    }

    public void OnRagdoll()
    {
        animator.SetTrigger("R key");
        ActivateRagdoll();
        print("Ragdoll ON!");
    }

    public void ActivateRagdoll()
    {
        if (isRagdoll == false)
        {
            isRagdoll = true;

            animator.enabled = false;

            SetRagdoll(true);

            if (audioSource != null && ragdollSound != null)
            {
                audioSource.PlayOneShot(ragdollSound);
            }
        }
        else
        {
            isRagdoll = false;

            animator.enabled = true;

            SetRagdoll(false);
        }

        
    }

    void SetRagdoll(bool enabled)
    {
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !enabled;

            if(enabled)
            {
                rb.linearVelocity = characterController.velocity;
            }
        }

        foreach (Collider col in ragdollColliders)
        {
            col.enabled = enabled;
        }

        thirdPersonController.enabled = !enabled;

        animator.enabled = !enabled;

        characterController.enabled = !enabled;

        if (audioSource != null && ragdollSound != null)
        {
            audioSource.PlayOneShot(ragdollSound);
        }
    }
}


## Unity Audio System
I implemented audio effects in Unity to make the character's actions more interactive and immersive. I used an AudioSource component to play imported sound files at specific moments during gameplay.
In my RagdollController script, I assigned an AudioClip containing a ragdoll sound. When ragdoll mode is activated, Unity plays the sound using the PlayOneShot() method. This allows the sound to play without interrupting other audio.
I also added sound effects to other character actions, such as flexing and celebration. For example, when the player presses the F key, the character performs a flex animation and plays a "Hell Yeah!" sound effect. When the player presses E, the celebration animation and its corresponding audio play.
These audio effects provide feedback to the player and make the animations feel more responsive. I also used Animation Events elsewhere in the project to trigger sounds and particle effects at specific points in character animations.
# VR-and-Gaming-Technologies-4
