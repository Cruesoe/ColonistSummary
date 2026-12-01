using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public abstract class TextColumn : SummaryColumn
    {
        protected abstract string CellText(PawnSummary row);

        protected abstract float Value(PawnSummary row);

        protected virtual Color CellColor(PawnSummary row) => Skin.Current.TextBright;

        protected virtual string CellTip(PawnSummary row) => "";

        public override void Cell(Rect rect, PawnSummary row)
        {
            string text = CellText(row);
            if (text.Length == 0) return;
            Skin.Current.Line(rect, text, CellColor(row), TextAnchor.MiddleCenter);
            string cellTip = CellTip(row);
            if (cellTip.Length > 0) Skin.Current.Tip(rect, label, cellTip);
        }

        public override int Compare(PawnSummary a, PawnSummary b) => Value(a).CompareTo(Value(b));
    }
}
