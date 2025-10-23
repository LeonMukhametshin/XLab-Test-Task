using System.Collections.Generic;
using UnityEngine;

public class ItemSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class CharacterItems
    {
        public Transform character;
        public GameObject currentItem;
        public List<GameObject> possibleItems = new List<GameObject>();
    }

    [SerializeField] private List<CharacterItems> charactersWithItems = new List<CharacterItems>();
    [SerializeField] private KeyCode switchKey = KeyCode.Space;

    private void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            SwitchAllItems();
        }
    }

    public void SwitchAllItems()
    {
        foreach (CharacterItems character in charactersWithItems)
        {
            if (character.character == null || character.possibleItems.Count == 0) continue;

            if (character.currentItem != null)
            {
                character.currentItem.SetActive(false);
            }

            GameObject newItem = GetRandomDifferentItem(character);
            newItem.SetActive(true);
            character.currentItem = newItem;
        }
    }

    private GameObject GetRandomDifferentItem(CharacterItems character)
    {
        if (character.possibleItems.Count == 1)
            return character.possibleItems[0];

        List<GameObject> availableItems = new List<GameObject>(character.possibleItems);
        availableItems.Remove(character.currentItem);

        int randomIndex = Random.Range(0, availableItems.Count);
        return availableItems[randomIndex];
    }
}
