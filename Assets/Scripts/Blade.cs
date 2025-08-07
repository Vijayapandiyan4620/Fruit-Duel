using UnityEngine;

public class Blade : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask sliceableLayer;
    public float minSwipeDistance = 0.01f;

    private Vector2 previousPosition;
    private TrailRenderer trailRenderer;
    private bool isSwiping = false;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        trailRenderer = GetComponent<TrailRenderer>();
        if (trailRenderer != null)
            trailRenderer.enabled = false;
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isSwiping = true;
            previousPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            if (trailRenderer != null)
                trailRenderer.enabled = true;
        }

        if (Input.GetMouseButton(0) && isSwiping)
        {
            Vector2 currentPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            TrySlice(previousPosition, currentPosition);
            previousPosition = currentPosition;
            transform.position = currentPosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isSwiping = false;
            if (trailRenderer != null)
                trailRenderer.enabled = false;
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 currentPosition = mainCamera.ScreenToWorldPoint(touch.position);

            if (touch.phase == TouchPhase.Began)
            {
                isSwiping = true;
                previousPosition = currentPosition;
                if (trailRenderer != null)
                    trailRenderer.enabled = true;
            }
            else if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) && isSwiping)
            {
                TrySlice(previousPosition, currentPosition);
                previousPosition = currentPosition;
                transform.position = currentPosition;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isSwiping = false;
                if (trailRenderer != null)
                    trailRenderer.enabled = false;
            }
        }
    }

    void TrySlice(Vector2 start, Vector2 end)
    {
        if ((end - start).sqrMagnitude < minSwipeDistance * minSwipeDistance)
            return;

        RaycastHit2D[] hits = Physics2D.LinecastAll(start, end, sliceableLayer);
        Debug.DrawLine(start, end, Color.red, 0.1f);

        foreach (var hit in hits)
        {
            if (hit.collider != null && hit.collider.CompareTag("Fruit"))
            {
                Fruit fruit = hit.collider.GetComponent<Fruit>();
                if (fruit != null)
                    fruit.Slice();
            }
        }
    }
}






