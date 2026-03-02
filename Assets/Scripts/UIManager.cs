using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // =========================
    // ⭐ STAR SETTINGS
    // =========================
    [Header("Star Settings")]
    public int maxStar = 10;   // 기본 스타 개수 설정

    private int currentStar = 0;

    [Header("Number Sprites (0~9)")]
    public Sprite[] numberSprites;

    [Header("Star UI")]
    public List<Image> currentStarDigits;
    public List<Image> maxStarDigits;

    // =========================
    // ❤️ HP SETTINGS (5칸 고정)
    // =========================
    [Header("HP UI")]
    public List<Image> hearts; // 5개

    public Sprite fullHeart;
    public Sprite halfHeart;
    public Sprite emptyHeart;

    private float currentHP = 5f;
    private const int maxHP = 5;

    // =========================

    [Header("Fade")]
    public Image fadeImage;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentHP = maxHP;
        currentStar = 0;

        UpdateStarUI();
        UpdateHPUI();
    }

    public IEnumerator FadeScreen()
    {
        float duration = 0.3f;
        float timer = 0f;

        // Fade In (어두워짐)
        while (timer < duration)
        {
            float alpha = Mathf.Lerp(0f, 1f, timer / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);

            timer += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 1f);

        yield return new WaitForSeconds(0.2f);

        // Fade Out
        timer = 0f;

        while (timer < duration)
        {
            float alpha = Mathf.Lerp(1f, 0f, timer / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);

            timer += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 0f);
    }

    // =====================================
    // ⭐ STAR
    // =====================================

    public void InitStar(int max)
    {
        maxStar = max;
        currentStar = 0;
        UpdateStarUI();
    }

    public void AddStar(int amount = 1)
    {
        currentStar += amount;
        currentStar = Mathf.Clamp(currentStar, 0, maxStar);

        UpdateStarUI();
        StartCoroutine(PopNumber(currentStarDigits));
    }

    void UpdateStarUI()
    {
        SetNumber(currentStarDigits, currentStar);
        SetNumber(maxStarDigits, maxStar);
    }

    IEnumerator PopNumber(List<Image> digits)
    {
        float duration = 0.15f;
        float timer = 0f;

        Vector3[] originalScales = new Vector3[digits.Count];

        for (int i = 0; i < digits.Count; i++)
            originalScales[i] = digits[i].transform.localScale;

        while (timer < duration)
        {
            float scale = Mathf.Lerp(1.3f, 1f, timer / duration);

            for (int i = 0; i < digits.Count; i++)
            {
                digits[i].transform.localScale =
                    originalScales[i] * scale;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < digits.Count; i++)
            digits[i].transform.localScale = originalScales[i];
    }

    void SetNumber(List<Image> digitImages, int value)
    {
        // 🔥 항상 2자리 고정
        string numberStr = value.ToString("D2"); // 01, 02, 10

        for (int i = 0; i < digitImages.Count; i++)
        {
            if (i < numberStr.Length)
            {
                int digit = numberStr[i] - '0';
                digitImages[i].sprite = numberSprites[digit];
                digitImages[i].gameObject.SetActive(true);
            }
            else
            {
                digitImages[i].gameObject.SetActive(false);
            }
        }
    }

    // =====================================
    // ❤️ HP (5칸 고정 / 반칸 단위)
    // =====================================

    public void SetHP(float hp)
    {
        currentHP = Mathf.Clamp(hp, 0f, maxHP);
        UpdateHPUI();
    }

    public void TakeDamage(float damage)
    {

        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);

        int damagedIndex = Mathf.FloorToInt(currentHP);

        if (damagedIndex >= 0 && damagedIndex < hearts.Count)
        {
            StartCoroutine(ShakeHeart(hearts[damagedIndex]));
        }

        UpdateHPUI();
    }

    IEnumerator ShakeHeart(Image heart)
    {
        Vector3 originalPos = heart.transform.localPosition;
        float duration = 0.2f;
        float strength = 10f;

        float timer = 0f;

        while (timer < duration)
        {
            float offsetX = Random.Range(-1f, 1f) * strength;
            heart.transform.localPosition = originalPos + new Vector3(offsetX, 0, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        heart.transform.localPosition = originalPos;
    }

    void UpdateHPUI()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            float heartValue = currentHP - i;

            if (heartValue >= 1f)
            {
                hearts[i].sprite = fullHeart;
            }
            else if (heartValue >= 0.5f)
            {
                hearts[i].sprite = halfHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    public void UpdateHP(float hp)
    {
        currentHP = Mathf.Clamp(hp, 0f, maxHP);
        UpdateHPUI();
    }
}

