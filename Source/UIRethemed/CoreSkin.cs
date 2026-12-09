using System;
using System.Collections.Generic;
using ColonistSummary;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonistSummaryUIRethemed
{
    [StaticConstructorOnStartup]
    public class CoreSkin : Skin
    {
        // Session lifetime: Phosphor icons by name, loaded on first use
        private readonly Dictionary<string, Texture2D?> icons = new Dictionary<string, Texture2D?>();
        private readonly List<SummaryStat> summary = new List<SummaryStat>();
        private readonly Func<SortChoices> readChoices;
        private readonly Func<bool> belongs = () => Find.WindowStack.IsOpen<MainTabWindow_ColonistSummary>();
        // Window lifetime: Core's copy of the sort list, rebuilt when the list changes
        private SortList? sortList;
        private int sortCount = -1;
        private SortChoices? choices;
        private Action? close;
        private Action? closeLater;

        static CoreSkin()
        {
            Use(new CoreSkin());
            SettingsWindow.UseTheme(ColonistSummaryMod.Instance);
        }

        public CoreSkin()
        {
            readChoices = ReadChoices;
        }

        public override Color TextBright => Theme.TextBright;
        public override Color TextDim => Theme.TextDim;
        public override Color TextFaint => Theme.TextFaint;
        public override Color TextYellow => Theme.TextYellow;
        public override Color TextRed => Theme.TextRed;
        public override Color TextGreen => Theme.TextGreen;
        public override Color Gray => Theme.HighlightGray;
        public override Color Green => Theme.HighlightGreen;
        public override Color Red => Theme.HighlightRed;
        public override Color Yellow => Theme.HighlightYellow;
        public override Color Blue => Theme.HighlightBlue;
        public override Color BG => Theme.BG;
        public override Color BGDark => Theme.BGDark;
        public override Color BGLight => Theme.BGLight;
        public override float Now => ThemeMotion.Now;
        public override bool Animates => ThemeMotion.On;
        public override bool IconHeadings => true;

        public override bool HoldTips
        {
            get => CoreWidgets.HoldTips;
            set => CoreWidgets.HoldTips = value;
        }

        public override Texture2D? Icon(string name)
        {
            if (name.Length == 0) return null;
            if (!icons.TryGetValue(name, out Texture2D? icon))
            {
                icon = CoreWidgets.Icon(name);
                icons[name] = icon;
            }
            return icon;
        }

        // Phosphor icons for the vanilla capacities; others use a heart
        public override Texture2D? CapacityIcon(string defName)
        {
            switch (defName)
            {
                case "Consciousness": return Icon("brain");
                case "Moving": return Icon("person-simple-walk");
                case "Manipulation": return Icon("hand-grabbing");
                case "Talking": return Icon("chat-text");
                case "Eating": return Icon("fork-knife");
                case "Sight": return Icon("eye");
                case "Hearing": return Icon("ear");
                case "Breathing": return Icon("wind");
                case "BloodFiltration": return Icon("drop");
                case "BloodPumping": return Icon("heartbeat");
                case "Metabolism": return Icon("flame");
                default: return Icon("heart");
            }
        }

        public override Texture? SkillIcon(SkillDef skill) => SkillRow.Icon(skill);

        public override Color SkillColor(int level) => SkillRow.LevelColor(level);

        public override Texture? PassionIcon(Passion passion) => PassionLooks.Icon(passion);

        public override bool TryPrognosis(Hediff hediff, out Prognosis p)
        {
            p = default;
            if (!HealthFacts.TryPrognosis(hediff, out HealthFacts.Prognosis core)) return false;
            p.immunizable = core.immunizable;
            p.fullyImmune = core.fullyImmune;
            p.needsTending = core.needsTending;
            p.fatalUntended = core.fatalUntended;
            p.immunity = core.immunity;
            p.severity = core.severity;
            p.scale = core.scale;
            p.daysToImmune = core.daysToImmune;
            p.daysToDeath = core.daysToDeath;
            p.outcome = (Outcome)(int)core.outcome;
            return true;
        }

        public override bool Run(string part, Action draw)
        {
            try
            {
                return Failsafe.Run(part, draw);
            }
            finally
            {
                CoreWidgets.HoldTips = false;
                Theme.CloseScrolls();
                Theme.Reset();
            }
        }

        public override bool Failed(string part) => Failsafe.Failed(part);

        public override void Later(Action action) => Failsafe.Later(action);

        public override void Reset() => Theme.Reset();

        public override void WindowBackground(Rect rect) => Rounded.WindowBackground(rect, Corners.TopRight);

        public override Rect TitleBar(Rect bar, Texture2D? icon, string name, float age, Action close)
        {
            if (close != this.close)
            {
                this.close = close;
                closeLater = () => Failsafe.Later(close);
            }
            return CoreWidgets.TitleBar(bar, icon, name, age, closeLater, ColonistSummaryMod.Instance);
        }

        public override float SortButtonWidth(string label) => SortMenu.ButtonWidth(label);

        public override void SortButton(Rect rect, Rect screen, string label, bool descending, string tip, SortList list)
        {
            if (list != sortList || list.sorts.Count != sortCount)
            {
                sortList = list;
                sortCount = list.sorts.Count;
                choices = Convert(list);
            }
            SortMenu.Button(rect, screen, label, descending, tip, readChoices, belongs);
        }

        private SortChoices ReadChoices()
        {
            SortChoices read = choices!;
            read.sortBy = sortList!.sortBy;
            read.descending = sortList.descending;
            return read;
        }

        private static SortChoices Convert(SortList list)
        {
            SortChoices converted = new SortChoices
            {
                title = list.title,
                sortBy = list.sortBy,
                descending = list.descending,
                pickSort = key =>
                {
                    if (key is SummaryColumn column) list.pick(column);
                },
                setDescending = list.setDescending
            };
            for (int i = 0; i < list.sorts.Count; i++)
            {
                SummaryColumn column = list.sorts[i].column;
                converted.sorts.Add(new SortOption(column, column.label, column.icon, list.sorts[i].accent, column.tip));
            }
            return converted;
        }

        public override void StopSearchOnClickAway() => SearchField.StopOnClickAway();

        public override bool Search(Rect rect, ref string text, string control, string hint, string found) => SearchField.Draw(rect, ref text, control, hint, found);

        public override void SummaryStrip(Rect room, List<Stat> stats)
        {
            summary.Clear();
            for (int i = 0; i < stats.Count; i++)
            {
                Stat stat = stats[i];
                summary.Add(new SummaryStat(Icon(stat.icon), stat.count, stat.color, stat.title, stat.tip));
            }
            CoreWidgets.SummaryStrip(room, summary);
        }

        public override bool Button(Rect rect, string label, Texture2D? icon, Color accent, bool enabled = true, string? tip = null, string? tipTitle = null, bool on = false)
        {
            return CoreWidgets.Button(rect, label, icon, accent, enabled, tip, GameFont.Small, tipTitle, on);
        }

        public override float ButtonWidth(string label) => CoreWidgets.Width(label) + 24f;

        public override Rect Panel(Rect rect, string title, Texture2D? icon, out Rect titleBar, float tools) => CoreWidgets.Panel(rect, title, icon, out titleBar, tools);

        public override void Line(Rect rect, string text, Color color, TextAnchor anchor) => CoreWidgets.Line(rect, text, color, GameFont.Small, anchor);

        public override float Width(string text) => CoreWidgets.Width(text);

        public override float HeadingWidth(string label) => 0f;

        public override void Tip(Rect rect, string title, string? body, Color? accent = null)
        {
            if (!CoreWidgets.HoldTips) HoverCard.Region(rect, TipId(rect), title, body, accent);
        }

        public override void SkillTip(Rect rect, int id, SkillRecord record)
        {
            if (!CoreWidgets.HoldTips) SkillCard.Region(rect, id, record);
        }

        public override float Hover(Rect rect, int salt, bool over) => ThemeMotion.Hover(rect, salt, over);

        public override void Fill(Rect rect, Color color) => Theme.Fill(rect, color);

        public override void Face(Rect rect, Color color, int corners = AllCorners) => Rounded.Fill(rect, color, (Corners)corners);

        public override void Border(Rect rect, Color color) => Rounded.Border(rect, color);

        public override void BeginBatch() => Rounded.BeginBatch();

        public override void EndBatch() => Rounded.EndBatch();

        public override void Gauge(Rect bar, float level, Color color) => CoreWidgets.Gauge(bar, level, color);

        public override void BleedingHeart(Rect rect, float bloodLeft, float bleedRate) => CoreWidgets.BleedingHeart(rect, bloodLeft, bleedRate, true);

        public override void SortMarker(Rect rect, bool descending) => CoreWidgets.SortMarker(rect, descending);

        public override void CenteredIcon(Rect box, Texture? icon, float size) => CoreWidgets.CenteredIcon(box, icon, size);

        public override void DrawIcon(Rect rect, Texture? icon, Color color) => CoreWidgets.DrawIcon(rect, icon, color);

        public override bool SortHeading(Rect cell, string label, Texture? icon, bool sorted, bool descending, string tip, bool left)
        {
            return CoreWidgets.SortHeading(cell, label, icon, sorted, descending, label, tip, left);
        }

        public override void Empty(Rect rect, string text) => CoreWidgets.Empty(rect, text);

        public override void Portrait(Rect slot, Pawn pawn, Color color) => CoreWidgets.Portrait(slot, pawn, color);

        public override void Slot(Rect slot, Color color, Thing thing)
        {
            Faces.Slot(slot, color, 1f);
            Faces.SlotThing(slot, thing, 3f);
        }

        public override bool AddButton(Rect rect, string title, string tip) => CoreWidgets.HeaderButton(rect, Icon("plus"), Theme.HighlightGreen, title, tip, 14f);

        public override bool? Tick(Rect box, object group, bool value, bool enabled, string tipTitle, string tip)
        {
            return CoreWidgets.Tick(box, group, value, Theme.HighlightGreen, enabled, false, false, -1f, tipTitle, tip);
        }

        public override void DrawSettings(Rect rect)
        {
            CoreSettingsPage.Draw(rect);
            SettingsCards.ThemeButton(rect, ColonistSummaryMod.Instance!.SettingsCategory());
        }
    }
}
