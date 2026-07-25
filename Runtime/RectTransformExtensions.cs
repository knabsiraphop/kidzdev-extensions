using UnityEngine;
using UnityEngine.EventSystems;

namespace KidzDev.Unity.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="RectTransform"/>.
    /// </summary>
    public static class RectTransformExtensions
    {
        /// <summary>
        /// Converts <paramref name="pointerEventData"/>'s screen position into a point local to this
        /// <see cref="RectTransform"/>, using the event's own <see cref="PointerEventData.pressEventCamera"/>.
        /// Wraps <see cref="RectTransformUtility.ScreenPointToLocalPointInRectangle"/> so callers don't have to
        /// re-derive the position/camera pair from the event themselves. Returns <c>false</c> when either
        /// argument is <c>null</c>.
        /// </summary>
        public static bool TryGetLocalPoint(this RectTransform rectTransform, PointerEventData pointerEventData, out Vector2 localPoint)
        {
            localPoint = default;

            if (rectTransform == null || pointerEventData == null)
                return false;

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
        }
    }
}
