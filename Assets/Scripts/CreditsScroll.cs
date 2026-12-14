
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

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

        yield return null;
        Canvas.ForceUpdateCanvases();
        creditsText.ForceMeshUpdate();

        float textHeight = creditsText.preferredHeight;

        content.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            textHeight + extraSpaceAtEnd
        );

        Canvas.ForceUpdateCanvases();

        scrollRect.StopMovement();

        content.anchoredPosition = new Vector2(
            content.anchoredPosition.x, 0f
        );

        scrollRect.verticalNormalizedPosition = 1f;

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

    // Back button
    public void BackToPreviousScreen()
    {
        string previousScene = PlayerPrefs.GetString(
            "PreviousScene", "Menu"
        );

        PlayerPrefs.DeleteKey("PreviousScene");

        SceneManager.LoadScene(previousScene);
    }
}
