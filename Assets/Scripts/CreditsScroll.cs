
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreditsScroll : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private TMP_Text creditsText;

    [Header("Settings")]
    [SerializeField] private float scrollSpeed = 30f;
    [SerializeField] private float extraSpaceAtEnd = 100f;

    private RectTransform content;
    private RectTransform viewport;
    private bool scrolling = false;

    private IEnumerator Start()
    {
        if (scrollRect == null)
            scrollRect = GetComponent<ScrollRect>();

        if (scrollRect == null || creditsText == null)
        {
            Debug.LogError("Assign the Scroll Rect and Credits Text!");
            yield break;
        }

        content = scrollRect.content;
        viewport = scrollRect.viewport;

        if (content == null || viewport == null)
        {
            Debug.LogError("Content or Viewport is missing!");
            yield break;
        }

        // Wait for the layout to update.
        yield return null;
        Canvas.ForceUpdateCanvases();
        creditsText.ForceMeshUpdate();

        // Calculate the complete text height.
        float textHeight = creditsText.preferredHeight;

        // Set the Content height.
        content.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            textHeight + extraSpaceAtEnd
        );

        Canvas.ForceUpdateCanvases();

        // Make sure the credits start at the top.
        scrollRect.StopMovement();
        content.anchoredPosition = new Vector2(
            content.anchoredPosition.x, 0f
        );

        scrollRect.verticalNormalizedPosition = 1f;

        // Wait one more frame before scrolling.
        yield return null;

        content.anchoredPosition = new Vector2(
            content.anchoredPosition.x, 0f
        );

        scrolling = true;
    }

    private void Update()
    {
        if (!scrolling)
            return;

        content.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        Vector3[] contentCorners = new Vector3[4];
        content.GetWorldCorners(contentCorners);

        Vector3[] viewportCorners = new Vector3[4];
        viewport.GetWorldCorners(viewportCorners);

        float contentBottom = contentCorners[0].y;
        float viewportTop = viewportCorners[1].y;

        if (contentBottom >= viewportTop)
        {
            scrolling = false;
        }
    }
}
