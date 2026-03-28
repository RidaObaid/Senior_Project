using UnityEngine;

public class HeavilySecureDoor : MonoBehaviour, IHackable
{
    [SerializeField] int programmedKeycardID = 1;

    // 1. Add a slot to drag your "Unlocked/Open" image here
    [Header("Visuals")]
    [SerializeField] Sprite unlockedSprite;

    bool isLocked = true;
    BoxCollider2D boxCollider; // Renamed to avoid warning
    SpriteRenderer spriteRenderer; // 2. Need this to change the image

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        // Get the renderer so we can swap the sprite later
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Inventory inventory = collision.gameObject.GetComponent<Inventory>();
            if (inventory != null)
            {
                PlayerHasPGKey(inventory);
                return;
            }
            Debug.Log("Inventory not found in: " + collision.gameObject.tag);
        }
    }

    public void ChangeState()
    {
        //This method should do nothing to the door as it is called from the terminal
        Debug.Log("The King's Chariot cannot be stopped!");
    }

    public void UnlockDoor()
    {
        isLocked = false;
        boxCollider.enabled = false;

        // 3. Swap the sprite to the unlocked version
        if (spriteRenderer != null && unlockedSprite != null)
        {
            spriteRenderer.sprite = unlockedSprite;
        }

        Debug.Log("Door unlocked");
    }

    private void PlayerHasPGKey(Inventory inventory)
    {
        if (inventory.HasItem(programmedKeycardID))
        {
            UnlockDoor();
        }
        else
        {
            Debug.Log("Programmed Keycard not found.");
        }
    }
}