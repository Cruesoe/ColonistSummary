using UnityEngine;
using Verse;

namespace ColonistSummary
{
    [StaticConstructorOnStartup]
    public class ImplantsColumn : SummaryColumn
    {
        private const float IconSize = 22f;
        private const float Step = 25f;
        public const int IconsShown = 4;


        public override bool HeadingLeft => true;

        public ImplantsColumn()
        {
            width = IconsShown * Step + 36f;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            HealthSummary health = row.Health;
            int count = health.implants.Count;
            if (count == 0) return;
            float y = Mathf.Round(rect.center.y - IconSize / 2f);
            int shown = Mathf.Min(count, IconsShown);
            for (int i = 0; i < shown; i++)
            {
                Rect icon = new Rect(rect.x + 6f + i * Step, y, IconSize, IconSize);
                ThingDef? def = health.implants[i];
                if (def != null) Widgets.ThingIcon(icon, def);
                else Skin.Current.DrawIcon(icon.ContractedBy(3f), Skin.Current.Icon("gear-six"), Skin.Current.Gray);
            }
            if (count > IconsShown)
            {
                Rect more = new Rect(rect.x + 6f + IconsShown * Step, rect.y, rect.xMax - rect.x - 8f - IconsShown * Step, rect.height);
                Skin.Current.Line(more, health.implantMore, Skin.Current.TextDim, TextAnchor.MiddleLeft);
            }
            Skin.Current.Tip(rect, label, health.implantTip);
        }

        public override int Compare(PawnSummary a, PawnSummary b) => a.Health.implants.Count.CompareTo(b.Health.implants.Count);
    }
}
