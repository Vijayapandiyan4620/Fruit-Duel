using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Fruit Settings")]
    public bool isBomb = false;
    public GameObject slicedFruitPrefab;
    public ParticleSystem splashEffect;

    [Header("Audio")]
    public AudioClip sliceSound;
    public AudioClip bombSound;

    private bool isSliced = false;
    [HideInInspector] public int seriesId = -1;

    // NEW: auto-destroy Y limit
    private float destroyY;

    void Start()
    {
        // Get spawner Y position and go a bit lower
        FruitSpawner spawner = FindObjectOfType<FruitSpawner>();
        if (spawner != null)
        {
            destroyY = spawner.yPosition - 1f; // 1 unit below spawn line
        }
        else
        {
            destroyY = -7f; // fallback if spawner not found
        }
    }

    void Update()
    {
        // Auto destroy when fruit falls below destroyY
        if (!isSliced && transform.position.y < destroyY)
        {
            // If part of a series, count as missed
            if (seriesId >= 0)
            {
                ComboSeriesManager.Instance?.RegisterMiss(seriesId);
            }
            Destroy(gameObject);
        }
    }

    public void Slice()
    {
        if (isSliced) return;
        isSliced = true;

        AudioClip clipToPlay = isBomb ? bombSound : sliceSound;
        if (clipToPlay != null)
        {
            AudioSource.PlayClipAtPoint(clipToPlay, transform.position);
        }

        if (isBomb)
        {
            GameManager.instance?.GameOver();
        }
        else
        {
            if (slicedFruitPrefab != null)
            {
                GameObject sliced = Instantiate(slicedFruitPrefab, transform.position, transform.rotation);
                Rigidbody2D[] slices = sliced.GetComponentsInChildren<Rigidbody2D>();
                foreach (var rb in slices)
                {
                    rb.AddForce(Random.insideUnitCircle * 5f, ForceMode2D.Impulse);
                }
                Destroy(sliced, 4f); // destroy halves after 3 sec
            }

            if (splashEffect != null)
            {
                Instantiate(splashEffect, transform.position, Quaternion.identity);
            }
 if (seriesId >= 0)
    {
        ScoreManager.instance?.AddScore(1, true); // combo = animate
        ComboSeriesManager.Instance?.RegisterSlice(seriesId);
    }
    else
    {
        ScoreManager.instance?.AddScore(1); // normal
    }
}

        Destroy(gameObject);
    }

    public bool IsSliced => isSliced;
}
