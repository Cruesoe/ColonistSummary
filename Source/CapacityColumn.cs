using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class CapacityColumn : BlockColumn
    {
        public readonly PawnCapacityDef capacity;
        // Place in SummaryColumns.Capacities and in each HealthSummary's arrays
        public readonly int index;

        public CapacityColumn(PawnCapacityDef capacity, int index)
        {
            this.capacity = capacity;
            this.index = index;
            label = capacity.LabelCap;
            tip = capacity.description.NullOrEmpty() ? capacity.LabelCap.ToString() : capacity.description;
            width = 50f;
        }

        public override Texture? HeadingIcon => Skin.Current.CapacityIcon(capacity.defName);


        public override void Cell(Rect rect, PawnSummary row)
        {
            HealthSummary health = row.Health;
            if (!health.capAble[index]) return;
            Skin.Current.Line(rect, health.capText[index], health.capColor[index], TextAnchor.MiddleCenter);
            if (health.capTip[index].Length > 0) Skin.Current.Tip(rect, label, health.capTip[index]);
        }

        // Capacities the body can't have sort lowest
        public override int Compare(PawnSummary a, PawnSummary b) => Value(a).CompareTo(Value(b));

        private float Value(PawnSummary row) => row.Health.capAble[index] ? row.Health.capLevel[index] : -1f;
    }
}
