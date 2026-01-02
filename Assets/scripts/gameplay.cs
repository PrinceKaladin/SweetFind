using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ObjectSpawnerAndFinder : MonoBehaviour
{
    public GameObject background;
    public Sprite[] bg_sprites;
    [Header("Настройки спавна")]
    [SerializeField] private GameObject[] objectPrefabs; // Массив префабов разных видов объектов
    [SerializeField] private int totalObjects = 30; // Общее количество объектов
    [SerializeField] private int minTypes = 3; // Минимальное количество видов
    [SerializeField] private int maxTypes = 5; // Максимальное количество видов
    [SerializeField] private float spawnPadding = 0.5f; // Отступ от краёв камеры

    [Header("UI")]
    [SerializeField] private UnityEngine.UI.Image targetSpriteImage; // Image для спрайта целевого типа
    [SerializeField] private Text remainingText; // Text для счётчика "Осталось: X"

    [Header("Эффекты")]
    [SerializeField] private GameObject highlightPrefab; // Prefab для подсветки (фон)
    [SerializeField] private AudioClip correctSound; // Звук правильного выбора
    [SerializeField] private AudioClip wrongSound; // Звук неправильного выбора
    private AudioSource audioSource; // Источник звука

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private GameObject targetPrefab;
    private int remainingToFind;

    void Start()
    {
        background.GetComponent<SpriteRenderer>().sprite = bg_sprites[Random.Range(0, bg_sprites.Length)];
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("Добавьте AudioSource к этому GameObject!");
            return;
        }

        if (objectPrefabs.Length == 0 || highlightPrefab == null)
        {
            Debug.LogError("Нет префабов объектов или highlight!");
            return;
        }

        // Динамические границы камеры
        Camera mainCam = Camera.main;
        float camHeight = 2f * mainCam.orthographicSize;
        float camWidth = camHeight * mainCam.aspect;
        Vector2 minSpawnArea = new Vector2(-camWidth / 2 + spawnPadding, -camHeight / 2 + spawnPadding);
        Vector2 maxSpawnArea = new Vector2(camWidth / 2 - spawnPadding, camHeight / 2 - spawnPadding);

        // Рандомно выбираем количество видов
        int numTypes = Random.Range(minTypes, maxTypes + 1);

        // Рандомно выбираем виды
        List<GameObject> selectedPrefabs = new List<GameObject>();
        while (selectedPrefabs.Count < numTypes)
        {
            GameObject prefab = objectPrefabs[Random.Range(0, objectPrefabs.Length)];
            if (!selectedPrefabs.Contains(prefab))
            {
                selectedPrefabs.Add(prefab);
            }
        }

        // Распределяем количество по видам
        int[] countsPerType = new int[numTypes];
        int remainingObjects = totalObjects;
        for (int i = 0; i < numTypes - 1; i++)
        {
            countsPerType[i] = Random.Range(1, remainingObjects - (numTypes - i - 1) + 1);
            remainingObjects -= countsPerType[i];
        }
        countsPerType[numTypes - 1] = remainingObjects;

        // Спавним объекты в пределах камеры
        for (int i = 0; i < numTypes; i++)
        {
            for (int j = 0; j < countsPerType[i]; j++)
            {
                Vector2 spawnPos = new Vector2(
                    Random.Range(minSpawnArea.x, maxSpawnArea.x),
                    Random.Range(minSpawnArea.y, maxSpawnArea.y)
                );
                GameObject obj = Instantiate(selectedPrefabs[i], spawnPos, Quaternion.identity);
                obj.tag = "Findable";
                spawnedObjects.Add(obj);
            }
        }

        // Выбираем тип для поиска
        targetPrefab = selectedPrefabs[Random.Range(0, numTypes)];
        remainingToFind = countsPerType[selectedPrefabs.IndexOf(targetPrefab)];

        // UI
        Sprite targetSprite = targetPrefab.GetComponent<SpriteRenderer>().sprite;
        targetSpriteImage.sprite = targetSprite;
        UpdateRemainingText();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.tag == "Findable")
            {
                GameObject clickedObj = hit.collider.gameObject;
                if (clickedObj.name.Contains(targetPrefab.name)) // Правильный тип
                {
                    StartCoroutine(CorrectClickRoutine(clickedObj));
                }
                else // Неправильный
                {
                    if (wrongSound != null && PlayerPrefs.GetInt("sound", 1) == 1) audioSource.PlayOneShot(wrongSound);
                }
            }
        }
    }

    private IEnumerator CorrectClickRoutine(GameObject obj)
    {
        // Подсветка
        GameObject highlight = Instantiate(highlightPrefab, obj.transform.position, Quaternion.identity);
        highlight.transform.localScale = obj.transform.localScale * 1.2f; // Чуть больше объекта
        obj.transform.position = new Vector3(obj.transform.position.x, obj.transform.position.y, -1);
        highlight.transform.position = new Vector3(obj.transform.position.x, obj.transform.position.y, -0.95f);
        // Звук
        if (correctSound != null && PlayerPrefs.GetInt("sound",1)==1) audioSource.PlayOneShot(correctSound);

        // Ждём 0.5 сек
        yield return new WaitForSeconds(0.5f);

        // Удаляем
        Destroy(highlight);
        Destroy(obj);
        remainingToFind--;
        UpdateRemainingText();

        if (remainingToFind <= 0)
        {
            SceneManager.LoadScene(3);
        }
    }

    private void UpdateRemainingText()
    {
        remainingText.text = $"{remainingToFind}";
    }
}