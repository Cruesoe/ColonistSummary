using UnityEngine;

namespace ColonistSummary
{
    public readonly struct SortEntry
    {
        public readonly SummaryColumn column;
        public readonly Color accent;

        public SortEntry(SummaryColumn column, Color accent)
        {
            this.column = column;
            this.accent = accent;
        }
    }
}
