using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class Blockade : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameObject crate;

    private Collider2D crateCollider;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damageTick = 5f;

    private float health;
    private bool playerInRange;
    private bool crateActive;

    private void Start()
    {
        health = maxHealth;
        crateActive = false;

        if (crate != null)
        {
            // Get the collider component from your crate
            crateCollider = crate.GetComponent<Collider2D>();
            DeactivateBarricadePhysics();
        }
    }

    private void Update()
    {
        if (crateActive)
        {
            health -= damageTick * Time.deltaTime;

            if (health <= 0)
            {
                BreakBarricade();
            }
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed || !playerInRange) return;

        health = maxHealth;
        crateActive = true;

        ActivateBarricadePhysics();
    }

    private void BreakBarricade()
    {
        health = 0;
        crateActive = false;
        DeactivateBarricadePhysics();
    }

    private void ActivateBarricadePhysics()
    {
        crate.layer = LayerMask.NameToLayer("Barricade");
    }

    private void DeactivateBarricadePhysics()
    {
        // Reset the layer so the player's physics collider can hit it
        crate.layer = LayerMask.NameToLayer("Default");

        if (crate.GetComponent<Rigidbody2D>() != null)
        {
            crate.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }
    }
        private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.UpdateInteractText("E");
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance.UpdateInteractText(" ");
            playerInRange = false;
        }
    }
}
