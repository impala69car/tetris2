using UnityEngine;
using UnityEngine.UI;

public class BodyPartsSelector : MonoBehaviour
{
    [Header("Character Setup")]
    [SerializeField] private SO_CharacterBody characterBody;
    [SerializeField] private BodyPartSelection[] bodyPartSelections;

    private void Start()
    {
        for (int i = 0; i < bodyPartSelections.Length; i++)
        {
            SyncCurrentBodyPartFromData(i);
        }
    }

    public void NextBodyPart(int partIndex)
    {
        if (!IsValidPartIndex(partIndex)) return;

        var selection = bodyPartSelections[partIndex];
        selection.bodyPartCurrentIndex = (selection.bodyPartCurrentIndex + 1) % selection.bodyPartOptions.Length;

        UpdateCharacterPart(partIndex);
    }

    public void PreviousBodyPart(int partIndex)
    {
        if (!IsValidPartIndex(partIndex)) return;

        var selection = bodyPartSelections[partIndex];
        selection.bodyPartCurrentIndex--;

        if (selection.bodyPartCurrentIndex < 0)
            selection.bodyPartCurrentIndex = selection.bodyPartOptions.Length - 1;

        UpdateCharacterPart(partIndex);
    }

    private bool IsValidPartIndex(int partIndex)
    {
        if (partIndex < 0 || partIndex >= bodyPartSelections.Length)
        {
            Debug.LogWarning($"Part index {partIndex} is out of range.");
            return false;
        }
        return true;
    }

    private void SyncCurrentBodyPartFromData(int partIndex)
    {
        var selection = bodyPartSelections[partIndex];
        var currentBodyPart = characterBody.characterBodyParts[partIndex].bodyPart;

        selection.bodyPartCurrentIndex = currentBodyPart.bodyPartAnimationID;
        selection.bodyPartNameTextComponent.text = currentBodyPart.bodyPartName;
    }

    private void UpdateCharacterPart(int partIndex)
    {
        var selection = bodyPartSelections[partIndex];
        var newPart = selection.bodyPartOptions[selection.bodyPartCurrentIndex];

        characterBody.characterBodyParts[partIndex].bodyPart = newPart;
        selection.bodyPartNameTextComponent.text = newPart.bodyPartName;
    }
}

[System.Serializable]
public class BodyPartSelection
{
    public string bodyPartName; 
    public SO_BodyPart[] bodyPartOptions;  
    public Text bodyPartNameTextComponent; 
    [HideInInspector] public int bodyPartCurrentIndex; 
}
