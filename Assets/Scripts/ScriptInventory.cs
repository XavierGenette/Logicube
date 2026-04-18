using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ScriptInventory : MonoBehaviour
{
    public Sprite slotNormal;
    public Sprite slotSelected;


    private List<Image> slots = new();
    private int selectedSlot = 0;

    private List<BlockType> hotbar_slots = new()
    {
        BlockType.Dirt,
        BlockType.Grass,
        BlockType.Stone,
        BlockType.Tnt,
    };

    [System.Serializable]
    public class BlockSpriteEntry
    {
        public BlockType type;
        public Sprite sprite;
    }

    public List<BlockSpriteEntry> blockSpritesList = new();
    private Dictionary<BlockType, Sprite> blockSprites;


    private PlayerAction playerAction;

    void Start()
    {
        playerAction = FindObjectOfType<PlayerAction>();

        blockSprites = new Dictionary<BlockType, Sprite>();

        foreach (var entry in blockSpritesList)
        {
            blockSprites[entry.type] = entry.sprite;
        }

        foreach (Transform child in transform)
        {
            Image img = child.GetComponent<Image>();
            if (img != null)
                slots.Add(img);
        }

        for (int i = 0; i < hotbar_slots.Count; i++)
        {
            BlockType type = hotbar_slots[i];

            if (blockSprites.TryGetValue(type, out Sprite sprite))
            {
                GameObject blockImgGO = new GameObject("BlockImage");
                blockImgGO.transform.SetParent(slots[i].transform);
                blockImgGO.transform.localPosition = Vector3.zero;
                blockImgGO.transform.localScale = new Vector3(1f, 0.4f, 1f); // Ajuste la taille du sprite dans le slot

                Image blockImg = blockImgGO.AddComponent<Image>();
                blockImg.sprite = sprite;
            }
        }

    }



    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            int direction = scroll > 0 ? -1 : 1;
            selectedSlot = (selectedSlot + direction + slots.Count) % slots.Count;
        }

        UpdateHotbarUI();
        updatePlayerAction();
    }

    void UpdateHotbarUI()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i == selectedSlot)
                slots[i].sprite = slotSelected;
            else
                slots[i].sprite = slotNormal;
        }

    }

    void updatePlayerAction()
    {
        if (selectedSlot < hotbar_slots.Count)
            playerAction.ChangeBlockType(hotbar_slots[selectedSlot]);
    }


}