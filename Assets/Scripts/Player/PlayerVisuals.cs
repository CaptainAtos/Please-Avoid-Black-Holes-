using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite thrustSprite;
    [SerializeField] private Sprite turboSprite;
    [SerializeField] private Sprite damageSprite;

    [Header("Damage Flash")]
    [SerializeField] private float damageSpriteTime = 0.15f;

    private SpriteRenderer sr;
    private float damageTimer;
    private ShipController shipController;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        shipController = GetComponent<ShipController>();
        sr.sprite = idleSprite;
    }

    private void Update()
    {
        damageTimer -= Time.deltaTime;

        if (damageTimer > 0f)
        {
            sr.sprite = damageSprite;
            return;
        }

        bool thrust = Input.GetKey(KeyCode.W);

        if (thrust && shipController.IsTurboActive())
        {
            sr.sprite = turboSprite;
        }
        else if (thrust)
        {
            sr.sprite = thrustSprite;
        }
        else
        {
            sr.sprite = idleSprite;
        }
    }

    public void ShowDamageSprite()
    {
        damageTimer = damageSpriteTime;
    }
}