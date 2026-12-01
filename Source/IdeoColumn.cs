using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class IdeoColumn : SummaryColumn
    {
        private const float IconSize = 22f;

        public IdeoColumn()
        {
            width = 34f;
            startsDescending = false;
        }

        public override bool Available => ModsConfig.IdeologyActive && !Find.IdeoManager.classicMode;

        public override string? Requirement => ModsConfig.IdeologyActive ? null : "Ideology";

        public override void Cell(Rect rect, PawnSummary row)
        {
            Ideo? ideo = row.pawn.Ideo;
            if (ideo == null) return;
            Rect icon = new Rect(Mathf.Round(rect.center.x - IconSize / 2f), Mathf.Round(rect.center.y - IconSize / 2f), IconSize, IconSize);
            float hover = Skin.Current.Hover(icon, 30411, Mouse.IsOver(icon));
            if (hover > 0f) Skin.Current.Face(icon.ExpandedBy(2f), new Color(1f, 1f, 1f, 0.08f * hover));
            Skin.Current.DrawIcon(icon, ideo.Icon, ideo.Color);
            Skin.Current.Tip(icon, label, row.ideoTip);
            if (Widgets.ButtonInvisible(icon))
            {
                Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Ideos);
                IdeoUIUtility.OpenIdeoInfo(ideo);
            }
        }

        public override int Compare(PawnSummary a, PawnSummary b) => Value(a).CompareTo(Value(b));

        private static int Value(PawnSummary row) => row.pawn.Ideo?.id ?? int.MinValue;
    }
}
