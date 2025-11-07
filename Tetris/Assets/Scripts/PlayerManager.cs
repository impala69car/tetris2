using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[SerializeField]
public class PlayerManager : MonoBehaviour
{

    //[Serializable]
    
    public string playerName;
        
    //Abilities
    public int strength;
    public int dexterity;
    public int constitution;
    public int intelligence;
    public int wisdom;
    public int charisma;

    public string race;
    public string playerClass;
    public string alignment;

    public int maxXp;
    public int currXp;
    public int maxHp;
    public int currHp;
    public int armorClass;
    public float walkSpeed;
    public float runSpeed;
    public float jumpHeight;

    public List<String> items;
    
    
    public static PlayerManager _instance;
   
    private void Awake()
    {
        
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(this.gameObject);
            _instance = this;
            //player = new Player();

        }
    }
    // ... (существующие поля)

    // Ссылки на UI-элементы
    [Header("UI References")]
    public Text healthText;
    public Text strengthText;
    public Dropdown alignmentDropdown;

    private void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (healthText != null) healthText.text = $"HP: {currHp}/{maxHp}";
        if (strengthText != null) strengthText.text = $"STR: {strength}";
        if (alignmentDropdown != null) alignmentDropdown.value = GetAlignmentIndex(alignment);
    }

    private int GetAlignmentIndex(string alignment)
    {
        string[] alignments = { "Lawful Good", "Neutral Good", "Chaotic Good", "Lawful Neutral", "True Neutral", "Chaotic Neutral", "Lawful Evil", "Neutral Evil", "Chaotic Evil" };
        return Array.IndexOf(alignments, alignment) + 1; // +1, так как 0 — это заголовок "Alignment"
    }

    public void OnAlignmentChanged(int index)
    {
        if (index == 0) return; // Пропускаем заголовок
        string[] alignments = { "Lawful Good", "Neutral Good", "Chaotic Good", "Lawful Neutral", "True Neutral", "Chaotic Neutral", "Lawful Evil", "Neutral Evil", "Chaotic Evil" };
        alignment = alignments[index - 1];
    }
}
