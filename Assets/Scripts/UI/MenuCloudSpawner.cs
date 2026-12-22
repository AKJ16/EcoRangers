using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuCloudSpawner : MonoBehaviour
{
    [Header("1. Cloud Images")]
    [SerializeField] private Sprite[] cloudSprites;

    [Header("2. Spawn Rate")]
    [Tooltip("Minimum wait time before spawning the next cloud.")]
    [SerializeField] private float minSpawnInterval = 6f;
    [Tooltip("Maximum wait time before spawning the next cloud.")]
    [SerializeField] private float maxSpawnInterval = 12f;
    [Tooltip("Small chance (0 to 1) for a second cloud to spawn closely right after.")]
    [SerializeField, Range(0f, 1f)] private float closePairChance = 0.15f;
    [Tooltip("Delay before the close-pair second cloud spawns.")]
    [SerializeField] private float closePairDelay = 1.2f;

    [Header("3. Cloud Speed")]
    [SerializeField] private float minSpeed = 15f;
    [SerializeField] private float maxSpeed = 30f;

    [Header("4. Spawn & Delete Anchors")]
    [Tooltip("Off-screen RectTransform on the left where clouds spawn. (Optional: uses Default Spawn X if null)")]
    [SerializeField] private RectTransform spawnAnchor;
    [Tooltip("Off-screen RectTransform on the right where clouds disappear. (Optional: uses Default Delete X if null)")]
    [SerializeField] private RectTransform deleteAnchor;

    [Header("Position & Scale Polish")]
    [SerializeField] private float defaultSpawnX = -1200f;
    [SerializeField] private float defaultDeleteX = 1200f;
    [SerializeField] private float minY = 50f;
    [SerializeField] private float maxY = 400f;
    [SerializeField] private float minScale = 0.8f;
    [SerializeField] private float maxScale = 1.2f;
    [SerializeField, Range(0f, 1f)] private float cloudAlpha = 0.85f;
    [Tooltip("Pre-populates the sky with moving clouds as soon as the menu opens so you don't wait for the first cloud.")]
    [SerializeField] private bool prewarmSky = true;
    [SerializeField] private int prewarmCount = 3;

    // Internal tracking
    private class ActiveCloud
    {
        public RectTransform rect;
        public float speed;
    }

    private readonly List<ActiveCloud> activeClouds = new List<ActiveCloud>();
    private RectTransform container;

    private void Awake()
    {
        container = GetComponent<RectTransform>();
    }

    private void Start()
    {
        if (cloudSprites == null || cloudSprites.Length == 0)
        {
            Debug.LogWarning("MenuCloudSpawner: No cloud sprites assigned in Inspector!");
            return;
        }

        if (prewarmSky)
        {
            Prewarm();
        }

        StartCoroutine(SpawnRoutine());
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime; // Unscaled so clouds still drift when paused/slowed
        float deleteX = GetDeleteX();

        for (int i = activeClouds.Count - 1; i >= 0; i--)
        {
            ActiveCloud cloud = activeClouds[i];

            if (cloud.rect == null)
            {
                activeClouds.RemoveAt(i);
                continue;
            }

            // Move slowly to the right
            cloud.rect.anchoredPosition += Vector2.right * (cloud.speed * dt);

            // Destroy once fully past the delete anchor
            if (cloud.rect.anchoredPosition.x >= deleteX)
            {
                Destroy(cloud.rect.gameObject);
                activeClouds.RemoveAt(i);
            }
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSecondsRealtime(waitTime);

            SpawnCloud(GetSpawnX());

            // Chance to spawn a cluster/pair close together
            if (Random.value < closePairChance)
            {
                yield return new WaitForSecondsRealtime(closePairDelay);
                SpawnCloud(GetSpawnX());
            }
        }
    }

    private void SpawnCloud(float startX)
    {
        if (cloudSprites.Length == 0) return;

        // Create UI Image GameObject
        GameObject cloudObj = new GameObject("Menu Cloud", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        cloudObj.transform.SetParent(container, false);

        RectTransform rt = cloudObj.GetComponent<RectTransform>();
        Image img = cloudObj.GetComponent<Image>();

        // Pick random cloud sprite
        Sprite sprite = cloudSprites[Random.Range(0, cloudSprites.Length)];
        img.sprite = sprite;
        img.SetNativeSize();
        img.raycastTarget = false; // Never block UI button clicks
        img.color = new Color(1f, 1f, 1f, cloudAlpha);

        // Random height & scale for depth variance
        float randomY = Random.Range(minY, maxY);
        float scale = Random.Range(minScale, maxScale);
        rt.localScale = Vector3.one * scale;
        rt.anchoredPosition = new Vector2(startX, randomY);

        // Slightly faster speeds for smaller/higher clouds for subtle parallax
        float speed = Random.Range(minSpeed, maxSpeed);

        activeClouds.Add(new ActiveCloud
        {
            rect = rt,
            speed = speed
        });
    }

    // Fills the sky immediately on menu load
    private void Prewarm()
    {
        float spawnX = GetSpawnX();
        float deleteX = GetDeleteX();
        float span = deleteX - spawnX;

        for (int i = 0; i < prewarmCount; i++)
        {
            float randomX = spawnX + (span * ((i + Random.Range(0.2f, 0.8f)) / prewarmCount));
            SpawnCloud(randomX);
        }
    }

    private float GetSpawnX()
    {
        return spawnAnchor != null ? spawnAnchor.anchoredPosition.x : defaultSpawnX;
    }

    private float GetDeleteX()
    {
        return deleteAnchor != null ? deleteAnchor.anchoredPosition.x : defaultDeleteX;
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize spawn & delete thresholds in the editor scene view
        Vector3 origin = transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin + new Vector3(GetSpawnX(), minY, 0), origin + new Vector3(GetSpawnX(), maxY, 0));
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin + new Vector3(GetDeleteX(), minY, 0), origin + new Vector3(GetDeleteX(), maxY, 0));
    }
}