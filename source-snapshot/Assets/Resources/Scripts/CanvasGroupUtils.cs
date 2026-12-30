using UnityEngine;
public static class CanvasGroupUtils
{
    public static void Toggle(this CanvasGroup canvasGroup, bool state)
    {
        float alpha = state ? 1f : 0f;
        canvasGroup.alpha = alpha;
        canvasGroup.interactable = state;
        canvasGroup.blocksRaycasts = state;
    }
}
