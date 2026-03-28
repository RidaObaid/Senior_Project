using UnityEngine;

public class Door : MonoBehaviour, IHackable
{
    [Header("Settings")]
    [SerializeField] private Sprite lockedSprite;   // Drag your "Locked" image here in Inspector
    [SerializeField] private Sprite unlockedSprite; // Drag your "Unlocked" image here in Inspector

    private bool isLocked = true;
    private BoxCollider2D boxCollider; // Renamed to avoid confusion with deprecated properties
    private SpriteRenderer spriteRenderer; // Reference to change the picture

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Ensure the door looks locked when the game starts
        spriteRenderer.sprite = lockedSprite;
    }

    public void ChangeState()
    {
        // 1. Toggle the locked state
        isLocked = !isLocked;
        Debug.Log("State has changed. Is Locked? " + isLocked);

        // 2. Toggle the collider 
        // (If locked, collider is ON. If unlocked, collider is OFF)
        boxCollider.enabled = isLocked;

        // 3. Change the picture based on the new state
        if (isLocked)
        {
            spriteRenderer.sprite = lockedSprite;
        }
        else
        {
            spriteRenderer.sprite = unlockedSprite;
        }
    }

    public bool IsLocked()
    {
        return isLocked;
    }
}