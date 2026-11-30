using UnityEngine;

public class Medkit : MonoBehaviour
{
    [SerializeField] int healAmount = 30;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth1 playerHealth = other.GetComponent<PlayerHealth1>();

        // Si el collider pertenece a un hijo del jugador,
        // buscamos también en el objeto padre.
        if (playerHealth == null)
        {
            playerHealth = other.GetComponentInParent<PlayerHealth1>();
        }

        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);

        }
    }
}
