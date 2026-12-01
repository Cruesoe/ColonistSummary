using UnityEngine;
using Verse;

namespace ColonistSummary
{
    [StaticConstructorOnStartup]
    public class InfectionColumn : SummaryColumn
    {
        private const float IconSize = 16f;


        public override bool HeadingLeft => true;

        public InfectionColumn()
        {
            width = 120f;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            if (row.infectionText.Length == 0) return;
            Color accent = DangerLook.Accent(row.infectionDanger);
            Rect icon = new Rect(rect.x + 6f, Mathf.Round(rect.center.y - IconSize / 2f), IconSize, IconSize);
            Skin.Current.DrawIcon(icon, Skin.Current.Icon("virus"), accent);
            Rect text = new Rect(icon.xMax + 5f, rect.y, rect.xMax - icon.xMax - 7f, rect.height);
            Skin.Current.Line(text, row.infectionText, DangerLook.Text(row.infectionDanger), TextAnchor.MiddleLeft);
            Skin.Current.Tip(rect, label, row.infectionTip, accent);
        }

        // Losing races first when sorted descending, soonest death first, then close races, then winning ones
        public override int Compare(PawnSummary a, PawnSummary b) => a.infectionRank.CompareTo(b.infectionRank);
    }
}
