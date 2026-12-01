using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class JobColumn : SummaryColumn
    {
        public override bool HeadingLeft => true;

        public JobColumn()
        {
            width = 200f;
            startsDescending = false;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            if (row.jobText.Length == 0) return;
            Rect text = new Rect(rect.x + 6f, rect.y, rect.width - 10f, rect.height);
            Skin.Current.Line(text, row.jobText, Skin.Current.TextBright, TextAnchor.MiddleLeft);
            Skin.Current.Tip(rect, label, row.jobText);
        }

        public override int Compare(PawnSummary a, PawnSummary b) => string.Compare(a.jobText, b.jobText, System.StringComparison.CurrentCultureIgnoreCase);
    }
}
