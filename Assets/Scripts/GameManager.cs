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
    public static GameManager Instance;

    [Header("Данные игры")]
    public List<Aesthetic> allAesthetics;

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

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartNewRound();
    }

    public void StartNewRound()
    {
        if (allAesthetics == null || allAesthetics.Count == 0) return;

        
        currentAesthetic = allAesthetics[Random.Range(0, allAesthetics.Count)];

        
        if (titleBannerTransform != null)
        {
            
            foreach (Transform child in titleBannerTransform)
            {
                Destroy(child.gameObject);
            }

            
            if (currentAesthetic.titlePrefab != null)
            {
                Instantiate(currentAesthetic.titlePrefab, titleBannerTransform);
            }

            
            Vector3 startPos = titleBannerTransform.position;
            startPos.y = startY;
            titleBannerTransform.position = startPos;
        }

       
        StartCoroutine(PlayRoundSequence());
    }

    private IEnumerator PlayRoundSequence()
    {
        
        yield return StartCoroutine(SpawnItemsRoutine());

        
        yield return new WaitForSeconds(0.5f);

        
        yield return StartCoroutine(SlideTitleBannerIn());
    }

    private IEnumerator SpawnItemsRoutine()
    {
        List<GameObject> roundPrefabs = new List<GameObject>();

        
        for (int i = 0; i < correctItemsCount; i++)
        {
            if (currentAesthetic.itemPrefabs.Count > 0)
            {
                GameObject randomCorrect = currentAesthetic.itemPrefabs[Random.Range(0, currentAesthetic.itemPrefabs.Count)];
                roundPrefabs.Add(randomCorrect);
            }
        }

        
        for (int i = 0; i < wrongItemsCount; i++)
        {
            Aesthetic randomOther = allAesthetics[Random.Range(0, allAesthetics.Count)];
            if (randomOther != currentAesthetic && randomOther.itemPrefabs.Count > 0)
            {
                GameObject randomWrong = randomOther.itemPrefabs[Random.Range(0, randomOther.itemPrefabs.Count)];
                roundPrefabs.Add(randomWrong);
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
    }
}
