using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayItem selectedItem =null;
    private Dictionary<string, PlayItem> itemDictionary;
    public static event Action<PlayItem> OnPlayerPlayedTurn;
    public static event Action<bool> OnInputLockChanged;
    // Set once per round; the scene reload creates a fresh, unlocked instance.
    private bool inputLocked;
    public bool IsInputLocked => inputLocked;

    private void OnEnable() => Timer.OnTimerOver += LockInput;
    private void OnDisable() => Timer.OnTimerOver -= LockInput;
    private void LockInput() => SetInputLocked(true);

    private void SetInputLocked(bool isLocked)
    {
        if (inputLocked == isLocked) return;
        inputLocked = isLocked;
        OnInputLockChanged?.Invoke(isLocked);
    }

    private void Start()
    {
        itemDictionary = new Dictionary<string, PlayItem>();
      
    }
    public void OnChooseSelection(string itemName )
    {
        if (inputLocked) return;

        List<PlayItem> items = GameManager.instance.items;
        foreach (var item in items)
        {
            itemDictionary[item.type.ToString()] = item;

        }

        if (itemDictionary.TryGetValue(itemName, out PlayItem _selectedItem))
        {
            selectedItem = _selectedItem;
            LockInput();
            OnPlayerPlayedTurn?.Invoke(this.selectedItem);
        }
        else
        {
            Debug.LogError($"Item {itemName} not found in dictionary!");
        }
    }
}
