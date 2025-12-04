using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [SerializeField] private float pickupAnimationDuration = 1f;
    private bool alreadyPickedUp = false;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !alreadyPickedUp)
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                alreadyPickedUp = true;
                PlayerMovement playerMovement = collision.GetComponent<PlayerMovement>();
                Animator playerAnimator = collision.GetComponent<Animator>();

                // Inicia a animação de pickup
                if (playerAnimator != null)
                {
                    playerAnimator.SetTrigger("pick");
                }

                // Notifica o movimento do jogador
                if (playerMovement != null)
                {
                    playerMovement.PickupSword();
                    playerMovement.StartPickupAnimation(pickupAnimationDuration);
                }

                // Destroi a espada após a animação terminar
                Destroy(gameObject, pickupAnimationDuration);
            }
        }
    }
}
