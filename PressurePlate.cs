using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public Door door;

    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite pressedSprite;
    private SpriteRenderer sr;
    private bool pressed = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = idleSprite;
    }
    public void PlayerStepped()
    {
        if (pressed) return;

        pressed = true;
        sr.sprite = pressedSprite;
        door.OpenDoor();
    }
}
