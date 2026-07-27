using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Aesthetic
{
    public string name;                     
    public GameObject titlePrefab;              
    public List<GameObject> itemPrefabs;    
}

public class GameManager : MonoBehaviour
{
    [SerializeField] public GameObject[] bannerPtefabs;
    private int currentBannerIndex = 0;
    public static GameManager Instance;
    private int itemCount = 0;
    [Header("Данные игры")]
    public List<Aesthetic> allAesthetics;

    [Header("Настройки эффекта проглатывания (Scale)")]
    [SerializeField] private float eatScaleFactor = 1.2f; 
    [SerializeField] private float scaleDuration = 0.2f;

    [Header("Настройки тряски баннера")]
    [SerializeField] private float shakeDuration = 0.3f;   
    [SerializeField] private float shakeMagnitude = 0.15f;

    [Header("Ссылки на сцену")]
    public Transform titleBannerTransform;    
    public Transform[] spawnPoints;           

    [Header("Настройки анимации выезда")]
    public float startY = 8f;
    public float targetY = 3.5f;
    public float slideDuration = 0.8f;

    [Header("Настройки спавна")]
    public int correctItemsCount = 3;
    public int wrongItemsCount = 3;

    private Aesthetic currentAesthetic;
    public TimerScript timer;
    

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(InitGameAndSpawnItems());  // Запускаем первый баннер
        
    }
    public void TriggerEatScale()
    {
        StartCoroutine(EatScaleRoutine());
    }
    public void TriggerWrongItemShake()
    {
        StartCoroutine(ShakeBannerRoutine());
    }
    private IEnumerator EatScaleRoutine()
    {
        if (titleBannerTransform == null) yield break;

        Vector3 originalScale = Vector3.one; // Базовый размер (1, 1, 1)
        Vector3 targetScale = originalScale * eatScaleFactor; // Увеличенный размер

        float elapsedTime = 0f;

        // 1. Быстро увеличиваем баннер (эффект "открыл рот")
        while (elapsedTime < scaleDuration / 2f)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (scaleDuration / 2f);
            titleBannerTransform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        elapsedTime = 0f;

        // 2. Плавно возвращаем к исходному размеру (эффект "проглотил")
        while (elapsedTime < scaleDuration / 2f)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (scaleDuration / 2f);
            titleBannerTransform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }

        // Фиксируем ровный масштаб
        titleBannerTransform.localScale = originalScale;
    }
    private IEnumerator ShakeBannerRoutine()
    {
        if (titleBannerTransform == null) yield break;

        Vector3 originalPosition = titleBannerTransform.position;
        float elapsedTime = 0f;

        while (elapsedTime < shakeDuration)
        {
            // Генерируем случайное смещение по X и Y
            float offsetX = Random.Range(-1f, 1f) * shakeMagnitude;
            float offsetY = Random.Range(-1f, 1f) * shakeMagnitude;

            titleBannerTransform.position = new Vector3(originalPosition.x + offsetX, originalPosition.y + offsetY, originalPosition.z);

            elapsedTime += Time.deltaTime;
            yield return null; // Ждем следующий кадр
        }

        // Обязательно возвращаем баннер в исходное положение
        titleBannerTransform.position = originalPosition;
    }
    private IEnumerator InitGameAndSpawnItems()
    {
        // Если нужно выбрать первую эстетику до спавна:
        if (allAesthetics != null && allAesthetics.Count > 0)
        {
            int randomIndex = Random.Range(0, allAesthetics.Count);
            currentAesthetic = allAesthetics[randomIndex];
        }

        // Спавним всю кучу предметов один раз
        yield return StartCoroutine(SpawnItemsRoutine());

        // Когда все предметы упали — запускаем первый баннер!
        StartNewRound();
    }
    public void StartNewRound()
    {
        if (allAesthetics == null || allAesthetics.Count == 0)
        {
            Debug.Log("Победа! Все эстетики пройдены!");
            return;
        }

        // Выбираем случайную эстетику
        int randomIndex = Random.Range(0, allAesthetics.Count);
        currentAesthetic = allAesthetics[randomIndex];

        // УДАЛЯЕМ её из списка, чтобы она больше не выпадала!
        allAesthetics.RemoveAt(randomIndex);

        if (titleBannerTransform != null)
        {
            // Очищаем старый дочерний баннер
            foreach (Transform child in titleBannerTransform)
            {
                Destroy(child.gameObject);
            }

            // Спавним префаб новой эстетики
            if (currentAesthetic.titlePrefab != null)
            {
                Instantiate(currentAesthetic.titlePrefab, titleBannerTransform);
            }

            // Возвращаем контейнер наверх для выезда
            Vector3 startPos = titleBannerTransform.position;
            startPos.y = startY;
            titleBannerTransform.position = startPos;
        }

        StartCoroutine(PlayRoundSequence());
    }

    private IEnumerator PlayRoundSequence()
    {
        yield return StartCoroutine(SlideTitleBannerIn());
    }

    private IEnumerator SpawnItemsRoutine()
    {
        List<GameObject> roundPrefabs = new List<GameObject>();


        foreach (GameObject itemPrefab in currentAesthetic.itemPrefabs)
        {
            roundPrefabs.Add(itemPrefab);
        }

        
        foreach (Aesthetic otherAesthetic in allAesthetics)
        {
            
            if (otherAesthetic != currentAesthetic)
            {
                // Берём КАЖДЫЙ предмет из этой чужой эстетики
                foreach (GameObject wrongItem in otherAesthetic.itemPrefabs)
                {
                    roundPrefabs.Add(wrongItem);
                }
            }
        }

        
        for (int i = 0; i < roundPrefabs.Count; i++)
        {
            GameObject temp = roundPrefabs[i];
            int randomIndex = Random.Range(i, roundPrefabs.Count);
            roundPrefabs[i] = roundPrefabs[randomIndex];
            roundPrefabs[randomIndex] = temp;
        }

        
        foreach (GameObject prefabToSpawn in roundPrefabs)
        {
            if (prefabToSpawn == null) continue;

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);

            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator SlideTitleBannerIn()
    {
        if (titleBannerTransform == null) yield break;

        float elapsedTime = 0f;
        Vector3 startPosition = new Vector3(titleBannerTransform.position.x, startY, titleBannerTransform.position.z);
        Vector3 targetPosition = new Vector3(titleBannerTransform.position.x, targetY, titleBannerTransform.position.z);

        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / slideDuration;

            
            t = t * t * (3f - 2f * t);

            titleBannerTransform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        titleBannerTransform.position = targetPosition;
        timer.StartTimer(60);
    }
    public void RegisterCorrectItem()
    {
        itemCount++;

        if (itemCount >= 3)
        {
            itemCount = 0; // Сбрасываем счётчик

            StartNewRound();
        }
    }
}
