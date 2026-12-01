using UnityEngine;

namespace ColonistSummary
{
    public abstract class BlockColumn : SummaryColumn
    {
        public abstract Texture? HeadingIcon { get; }
    }
}
