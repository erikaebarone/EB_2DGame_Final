using UnityEngine;
using TMPro;

public class PlayerShield : MonoBehaviour
{
    public float shieldDuration = 10f;
    public GameObject shieldVisual;
    public TMP_Text shieldText;

    private float shieldTimer;
    public bool isShieldActive = false;

    void Start()
    {
        UpdateShieldVisual();
    }

    void Update()
    {
        if (isShieldActive)
        {
            shieldTimer -= Time.deltaTime;

            if (shieldTimer <= 0)
            {
                isShieldActive = false;
            }
        }

        UpdateShieldVisual();
    }

    public void ActivateShield()
    {
        isShieldActive = true;
        shieldTimer = shieldDuration;
        UpdateShieldVisual();
    }

    void UpdateShieldVisual()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(isShieldActive);

        if (shieldText != null)
        {
            shieldText.text = isShieldActive
                ? "Shield: " + Mathf.CeilToInt(shieldTimer) + "s"
                : "Shield: OFF";
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        DestroyEnemy(other);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DestroyEnemy(collision.collider);
    }

    void DestroyEnemy(Collider2D other)
    {
        if (!isShieldActive)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy != null)
            Destroy(enemy.gameObject);
    }
}