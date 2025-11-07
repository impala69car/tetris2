using System.Collections.Generic;
using UnityEngine;

public class BodyPartsManager : MonoBehaviour
{
    [Header("Character Body Configuration")]
    [SerializeField] private SO_CharacterBody characterBody;

    [Header("Body Part Setup")]
    [SerializeField] private string[] bodyPartTypes = { "Head", "Body", "Arms", "Legs" };
    [SerializeField] private string[] characterStates = { "Idle", "Run", "Jump" };
    [SerializeField] private string[] characterDirections = { "Up", "Down", "Left", "Right" };

    private Animator animator;
    private AnimatorOverrideController animatorOverrideController;
    private AnimationClipOverrides defaultAnimationClips;
    public void ChangeBodyPart(int partIndex, SO_BodyPart newPart)
    {
        if (partIndex < 0 || partIndex >= characterBody.characterBodyParts.Length) return;
        characterBody.characterBodyParts[partIndex].bodyPart = newPart;
        UpdateBodyParts();
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        animatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animatorOverrideController;

        defaultAnimationClips = new AnimationClipOverrides(animatorOverrideController.overridesCount);
        animatorOverrideController.GetOverrides(defaultAnimationClips);

       // UpdateBodyParts();
    }

    public void UpdateBodyParts()
    {
        for (int partIndex = 0; partIndex < bodyPartTypes.Length; partIndex++)
        {
            string partType = bodyPartTypes[partIndex];
            string partID = characterBody.characterBodyParts[partIndex].bodyPart.bodyPartAnimationID.ToString();

            foreach (string state in characterStates)
            {
                foreach (string direction in characterDirections)
                {
                    string overrideKey = $"{partType}_0_{state}_{direction}";
                    string clipPath = $"Player Animations/{partType}/{partType}_{partID}_{state}_{direction}";

                    AnimationClip loadedClip = Resources.Load<AnimationClip>(clipPath);

                    if (loadedClip == null)
                    {
                        Debug.LogWarning($"Animation not found at path: {clipPath}");
                        continue;
                    }
                    defaultAnimationClips[overrideKey] = loadedClip;
                }
            }
        }
        animatorOverrideController.ApplyOverrides(defaultAnimationClips);
    }

    public class AnimationClipOverrides : List<KeyValuePair<AnimationClip, AnimationClip>>
    {
        public AnimationClipOverrides(int capacity) : base(capacity) { }
        public AnimationClip this[string name]
        {
            get
            {
                var pair = Find(x => x.Key != null && x.Key.name.Equals(name));
                return pair.Equals(default(KeyValuePair<AnimationClip, AnimationClip>)) ? null : pair.Value;
            }
            set
            {
                int index = FindIndex(x => x.Key != null && x.Key.name.Equals(name));
                if (index != -1)
                    this[index] = new KeyValuePair<AnimationClip, AnimationClip>(this[index].Key, value);
            }
        }
    }
}