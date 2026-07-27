using UnityEngine;

public class TimerScript : MonoBehaviour
{
    [Header("Настройка времени")]
    [SerializeField] private float timeRemaining = 60f;
    private bool isTimerRun = false;

    [Header("Cылки на цифры(Sprite Renderer)")]
    [SerializeField] private SpriteRenderer tensRenderer;
    [SerializeField] private SpriteRenderer unitsRenderer;

    [Header("Массив спрайтов цифр(0-9)")]
    [SerializeField] private Sprite[] digitsSprite;

    private void Update()
    {
        if (isTimerRun)
        {
            timeRemaining -= Time.deltaTime;

            // Если время вышло
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                isTimerRun = false;
                // Здесь можно вызвать событие проигрыша, например: GameManager.Instance.GameOver();
            }

            // Обновляем цифры на экране каждый кадр
            UpdateTimerDisplay();
        }
    }
    private void UpdateTimerDisplay()
    {
        // Округляем секунды в целое число
        int seconds = Mathf.CeilToInt(timeRemaining);

        // Математика разделения:
        int tens = seconds / 10;
        int units = seconds % 10;

        // Назначаем спрайты из массива по полученному индексу
        if (tens < digitsSprite.Length) tensRenderer.sprite = digitsSprite[tens];
        if (units < digitsSprite.Length) unitsRenderer.sprite = digitsSprite[units];
    }
    public void StartTimer(float seconds)
    {
        timeRemaining = seconds;
        isTimerRun = true;
        UpdateTimerDisplay();
    }
    public void StopTimer()
    {
        isTimerRun = false;
    }
}
