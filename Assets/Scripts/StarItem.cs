using UnityEngine;

public class StarItem : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            UIManager.Instance.AddStar(value);
            Destroy(gameObject);
        }
    }
}