using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController player =
                collision.gameObject.GetComponent<PlayerController>();

            if (player != null)
            {
                Vector2 hitDir =
                    (collision.transform.position - transform.position).normalized;

                player.TakeHit(hitDir);
            }
        }
    }
}