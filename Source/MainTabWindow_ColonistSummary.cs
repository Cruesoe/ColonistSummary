using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class MainTabWindow_ColonistSummary : MainTabWindow
    {
        private const string Part = "Colonist Summary";
        private const float TitleHeight = 40f;
        private const float Pad = 6f;
        private const float MinWidth = 900f;
        private const float MinHeight = 360f;
        private const float UsualMinHeight = 560f;
        private const float MaxHeight = 900f;
        private const float HeightOfScreen = 0.8f;
        private const float MinSearchWidth = 140f;
        private const float MaxSearchWidth = 240f;
        private const float ControlHeight = 28f;
        private const string SearchControl = "ColonistSummary_Search";

        // Session lifetime, from translations only
        private static string? searchHint;
        private static string? searchTitle;
        private static string? searchTip;
        private static string? sortMenuTitle;
        private static string? summaryLabel;
        private static string? summaryTip;
        private static string? healthLabel;
        private static string? healthTip;
        private static float summaryWidth;
        private static float healthWidth;

        private readonly Action draw;
        private readonly Action close;
        private Rect inner;
        private float openedAt;
        private int laidOut = -1;
        private string sortLabel = "";
        private string sortTip = "";
        private string searchFound = "";
        private SortList? choices;
        private int choicesKey = -1;

        public MainTabWindow_ColonistSummary()
        {
            doWindowBackground = false;
            draw = DrawContents;
            close = () => Find.MainTabsRoot.EscapeCurrentTab();
        }

        protected override float Margin => 0f;

        // As wide as the columns and 80% of the screen high, scaled or filled by the size settings; fit to colonists shrinks it to the rows
        public override Vector2 RequestedTabSize
        {
            get
            {
                SummaryData.Refresh();
                ColonistSummarySettings settings = ColonistSummaryMod.Settings;
                float width = Mathf.Max(MinWidth, Mathf.Ceil(SummaryTable.ContentWidth + 16f + 8f + Pad * 2f));
                float height = Mathf.Clamp(UI.screenHeight * HeightOfScreen, UsualMinHeight, MaxHeight);
                Vector2 size = settings.size.Size(new Vector2(width, height));
                if (settings.fitToColonists)
                {
                    // Every colonist counts, so searching never moves the window
                    float rows = SummaryData.all.Count * (SummaryTable.RowHeight + SummaryTable.RowGap);
                    float fit = TitleHeight + Pad + SummaryTable.PanelChrome + BlockHeader.Height + SummaryTable.RowGap + rows + Pad * 2f;
                    // Room for the sideways scroll bar when the columns don't fit the width
                    if (size.x < width) fit += SummaryTable.ScrollBar;
                    size.y = Mathf.Min(size.y, Mathf.Max(MinHeight, Mathf.Ceil(fit)));
                }
                return size;
            }
        }

        public override void WindowUpdate()
        {
            base.WindowUpdate();
            ColonistSummaryMod.Settings.size.Follow(this, RequestedTabSize);
        }

        public override void PreOpen()
        {
            SummaryData.Clear();
            BlockHeader.Opened();
            SummaryTable.Opened();
            searchHint ??= "ColonistSummary_SearchHint".Translate();
            searchTitle ??= "ColonistSummary_Search".Translate();
            searchTip ??= "ColonistSummary_SearchTip".Translate();
            sortMenuTitle ??= "ColonistSummary_SortMenu".Translate();
            summaryLabel ??= "ColonistSummary_Page_Summary".Translate();
            summaryTip ??= "ColonistSummary_Page_SummaryTip".Translate();
            healthLabel ??= "ColonistSummary_Page_Health".Translate();
            healthTip ??= "ColonistSummary_Page_HealthTip".Translate();
            summaryWidth = Mathf.Ceil(Skin.Current.ButtonWidth(summaryLabel) + 20f);
            healthWidth = Mathf.Ceil(Skin.Current.ButtonWidth(healthLabel) + 20f);
            laidOut = -1;
            choices = null;
            base.PreOpen();
        }

        public override void PostOpen()
        {
            base.PostOpen();
            openedAt = Skin.Current.Now;
        }

        public override void PostClose()
        {
            base.PostClose();
            SummaryData.Clear();
        }

        public override void DoWindowContents(Rect inRect)
        {
            SummaryData.Refresh();
            if (laidOut != SummaryData.version) Relabel();
            inner = inRect;
            if (Skin.Current.Failed(Part)) Skin.FallBack(null);
            try
            {
                if (!Skin.Current.Run(Part, draw)) Skin.FallBack(null);
            }
            catch (Exception ex) when (Skin.Themed)
            {
                Skin.FallBack(ex);
            }
        }

        // Strings that change only with the rows, the sort or the search
        private void Relabel()
        {
            laidOut = SummaryData.version;
            sortLabel = SummaryData.sortBy.label;
            string direction = SummaryData.descending ? "ColonistSummary_Descending".Translate() : "ColonistSummary_Ascending".Translate();
            sortTip = "ColonistSummary_SortButtonTip".Translate(sortLabel, direction);
            searchFound = "ColonistSummary_SearchFound".Translate(SummaryData.shown.Count);
        }

        private float Age => Skin.Current.Animates ? Skin.Current.Now - openedAt : float.MaxValue;

        private void DrawContents()
        {
            Skin.Current.StopSearchOnClickAway();
            Skin.Current.WindowBackground(inner);
            Rect rect = inner.ContractedBy(Pad);
            Rect titleBar = new Rect(rect.x, rect.y, rect.width, TitleHeight);
            TitleBar(titleBar);
            SummaryTable.Draw(new Rect(rect.x, titleBar.yMax + Pad, rect.width, rect.yMax - titleBar.yMax - Pad));
        }

        private void TitleBar(Rect rect)
        {
            Skin s = Skin.Current;
            Rect room = s.TitleBar(rect, s.Icon(SummaryColumns.TitleIcon), def.LabelCap, Age, close);
            float y = Mathf.Round(rect.center.y - ControlHeight / 2f);

            float sortWidth = s.SortButtonWidth(sortLabel);
            Rect sort = new Rect(room.xMax - sortWidth, y, sortWidth, ControlHeight);
            s.SortButton(sort, new Rect(windowRect.position + sort.position, sort.size), sortLabel, SummaryData.descending, sortTip, SortChoices());

            float searchWidth = Mathf.Clamp(sort.x - 4f - room.x - 32f, MinSearchWidth, MaxSearchWidth);
            Rect search = new Rect(sort.x - 4f - searchWidth, y, searchWidth, ControlHeight);
            if (s.Search(search, ref SummaryData.search, SearchControl, searchHint!, searchFound))
            {
                SummaryData.SetDirty();
            }
            Skin.Current.Tip(search, searchTitle!, searchTip);

            float x = PageButton(room.x + 16f, y, summaryWidth, SummaryPage.Summary, summaryLabel!, s.Icon(SummaryColumns.ColonistsIcon), summaryTip!);
            x = PageButton(x + 4f, y, healthWidth, SummaryPage.Health, healthLabel!, s.Icon(SummaryColumns.HealthIcon), healthTip!);
            s.SummaryStrip(new Rect(x + 12f, y, search.x - 8f - x - 12f, ControlHeight), SummaryData.stats);
        }

        // Returns its right edge
        private static float PageButton(float x, float y, float width, SummaryPage page, string label, Texture2D? icon, string tip)
        {
            bool on = SummaryData.page == page;
            if (Skin.Current.Button(new Rect(x, y, width, ControlHeight), label, icon, Skin.Current.Green, true, tip, label, on) && !on)
            {
                SummaryData.SetPage(page);
            }
            return x + width;
        }

        // Sort menu choices, read by the menu every frame; rebuilt when the page or its shown columns change
        private static int ChoicesKey => (int)SummaryData.page * 10000 + SummaryData.columns.Count;

        private SortList SortChoices()
        {
            if (choices == null || choicesKey != ChoicesKey)
            {
                choices = BuildChoices();
                choicesKey = ChoicesKey;
            }
            choices.sortBy = SummaryData.sortBy;
            choices.descending = SummaryData.descending;
            return choices;
        }

        private SortList BuildChoices()
        {
            SortList choices = new SortList
            {
                title = sortMenuTitle!,
                sortBy = SummaryData.sortBy,
                descending = SummaryData.descending,
                pick = column =>
                {
                    if (column != SummaryData.sortBy)
                    {
                        SummaryData.sortBy = column;
                        SummaryData.descending = column.startsDescending;
                        SummaryData.SetDirty();
                    }
                },
                setDescending = value =>
                {
                    SummaryData.descending = value;
                    SummaryData.SetDirty();
                }
            };
            Add(choices, SummaryColumns.Usual, Skin.Current.Gray);
            Add(choices, SummaryColumns.Name, Skin.Current.Gray);
            for (int i = 0; i < SummaryData.columns.Count; i++)
            {
                SummaryColumn column = SummaryData.columns[i];
                Add(choices, column, column is BlockColumn ? Skin.Current.Yellow : Skin.Current.Green);
            }
            return choices;
        }

        private static void Add(SortList choices, SummaryColumn column, Color accent)
        {
            choices.sorts.Add(new SortEntry(column, accent));
        }
    }
}
