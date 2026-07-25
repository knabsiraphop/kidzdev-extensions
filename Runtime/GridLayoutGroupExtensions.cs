using UnityEngine;
using UnityEngine.UI;

namespace KidzDev.Unity.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GridLayoutGroup"/>.
    /// </summary>
    public static class GridLayoutGroupExtensions
    {
        /// <summary>
        /// Sets <see cref="GridLayoutGroup.cellSize"/> so that exactly <paramref name="rows"/> ×
        /// <paramref name="columns"/> cells fill <paramref name="rect"/>, accounting for
        /// <paramref name="padding"/> (applied once per edge) and <paramref name="spacing"/> (applied between
        /// cells). Does not touch <see cref="GridLayoutGroup.spacing"/> itself — callers that also want the grid
        /// to use <paramref name="spacing"/> between cells should set it separately. No-op when
        /// <paramref name="rows"/> or <paramref name="columns"/> is not positive.
        /// </summary>
        public static void FitCells(this GridLayoutGroup gridLayoutGroup, int rows, int columns, float padding, float spacing, Rect rect)
        {
            if (rows <= 0 || columns <= 0)
                return;

            float cellWidth = (rect.width - (padding * 2f) - (spacing * (columns - 1))) / columns;
            float cellHeight = (rect.height - (padding * 2f) - (spacing * (rows - 1))) / rows;

            gridLayoutGroup.cellSize = new Vector2(cellWidth, cellHeight);
        }
    }
}
