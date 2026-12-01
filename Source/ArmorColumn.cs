using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class ArmorColumn : SummaryColumn
    {
        private const float GaugeHeight = 4f;

        private readonly int index;

        public ArmorColumn(int index)
        {
            this.index = index;
            width = 62f;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            Rect text = new Rect(rect.x, rect.y + 2f, rect.width, rect.height - GaugeHeight - 6f);
            Skin.Current.Line(text, row.armorText[index], Skin.Current.TextBright, TextAnchor.MiddleCenter);
            Rect gauge = new Rect(rect.x + 8f, rect.yMax - GaugeHeight - 5f, rect.width - 16f, GaugeHeight);
            Skin.Current.Gauge(gauge, row.armor[index], Skin.Current.Blue);
            Skin.Current.Tip(rect, label, tip);
        }

        public override int Compare(PawnSummary a, PawnSummary b) => a.armor[index].CompareTo(b.armor[index]);
    }
}
