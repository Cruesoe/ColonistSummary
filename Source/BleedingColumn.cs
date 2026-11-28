using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class BleedingColumn : SummaryColumn
    {
        private const float HeartSize = 18f;

        public override bool HeadingLeft => true;

        public BleedingColumn()
        {
            width = 84f;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            if (row.bleedText.Length == 0) return;
            Rect heart = new Rect(rect.x + 6f, Mathf.Round(rect.center.y - HeartSize / 2f), HeartSize, HeartSize);
            CoreWidgets.BleedingHeart(heart, row.bloodLeft, row.bleedRate, true);
            Rect text = new Rect(heart.xMax + 4f, rect.y, rect.xMax - heart.xMax - 6f, rect.height);
            CoreWidgets.Line(text, row.bleedText, DangerLook.Text(row.bleedDanger), GameFont.Small, TextAnchor.MiddleLeft);
            CoreWidgets.Tip(rect, label, row.bleedTip, null, DangerLook.Accent(row.bleedDanger));
        }

        // Soonest death first when sorted descending, then the fastest bleeding
        public override int Compare(PawnSummary a, PawnSummary b) => Value(a).CompareTo(Value(b));

        private static float Value(PawnSummary row) => row.bleedDeathTicks < int.MaxValue ? 1e9f - row.bleedDeathTicks : row.bleedRate;
    }
}
