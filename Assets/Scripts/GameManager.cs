using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int maxHP = 5;
    public int currentHP;

    void Awake()
    {
        Instance = this;
        currentHP = maxHP;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        UIManager.Instance.UpdateHP(currentHP);
    }
}