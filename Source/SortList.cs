using System;
using System.Collections.Generic;
using UnityEngine;

namespace ColonistSummary
{
    // The sort menu's choices; Core's sort menu reads it each frame
    public class SortList
    {
        public string title = "";
        public readonly List<SortEntry> sorts = new List<SortEntry>();
        public SummaryColumn sortBy = null!;
        public bool descending;
        public Action<SummaryColumn> pick = null!;
        public Action<bool> setDescending = null!;
    }
}
