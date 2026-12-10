using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    // The vanilla look; the UI Rethemed add-on replaces Current with its own skin when Core is active
    [StaticConstructorOnStartup]
    public class Skin
    {
        public const int AllCorners = 15;
        public const int LeftCorners = 5;
        private const float HeadHeight = 30f;
        private const float ScrollBar = 16f;

        private static readonly Skin Vanilla = new Skin();
        private static readonly Texture2D BleedingTex = ContentFinder<Texture2D>.Get("UI/Icons/Medical/Bleeding");
        private static readonly Texture2D SortingTex = ContentFinder<Texture2D>.Get("UI/Icons/Sorting");
        private static readonly Texture2D SortingDescendingTex = ContentFinder<Texture2D>.Get("UI/Icons/SortingDescending");
        private static readonly Color Faint = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color YellowText = new Color(1f, 0.85f, 0.4f);
        private static readonly Color RedText = new Color(0.9f, 0.4f, 0.35f);
        private static readonly Color GreenText = new Color(0.5f, 0.85f, 0.5f);
        private static readonly Color Back = new Color(0f, 0f, 0f, 0.15f);
        private static readonly Color BackDark = new Color(0f, 0f, 0f, 0.3f);
        private static readonly Color BackLight = new Color(1f, 1f, 1f, 0.15f);
        private static readonly Color HoverTint = new Color(1f, 1f, 1f, 0.05f);

        public static Skin Current { get; private set; } = Vanilla;

        public static bool Themed => Current != Vanilla;

        // Run lifetime: clicks queued while drawing, run once the draw ends
        private readonly List<Action> later = new List<Action>();
        // Session lifetime: truncated labels keyed by their full text
        private readonly Dictionary<string, string> truncated = new Dictionary<string, string>();
        // Session lifetime: skill tooltips by row and skill, rebuilt when the level or passion changes
        private readonly Dictionary<int, (int level, Passion passion, string text)> skillTips = new Dictionary<int, (int, Passion, string)>();

        public static void Use(Skin skin) => Current = skin;

        public static void FallBack(Exception? cause)
        {
            if (Current == Vanilla) return;
            Current = Vanilla;
            SummaryCache.Clear();
            SummaryData.SetDirty();
            Log.Warning("[Colonist Summary] UI Rethemed look failed; using the vanilla look for this session." + (cause == null ? "" : " " + cause));
        }

        public static Color Fade(Color color, float alpha) => new Color(color.r, color.g, color.b, color.a * alpha);

        public virtual Color TextBright => Color.white;
        public virtual Color TextDim => Color.gray;
        public virtual Color TextFaint => Faint;
        public virtual Color TextYellow => YellowText;
        public virtual Color TextRed => RedText;
        public virtual Color TextGreen => GreenText;
        public virtual Color Gray => new Color(0.75f, 0.75f, 0.75f);
        public virtual Color Green => GreenText;
        public virtual Color Red => RedText;
        public virtual Color Yellow => YellowText;
        public virtual Color Blue => new Color(0.45f, 0.65f, 1f);
        public virtual Color BG => Back;
        public virtual Color BGDark => BackDark;
        public virtual Color BGLight => BackLight;
        public virtual float Now => Time.realtimeSinceStartup;
        public virtual bool Animates => false;
        public virtual bool HoldTips { get; set; }
        // Text headings need room for their labels
        public virtual bool IconHeadings => false;

        public virtual Texture2D? Icon(string name) => null;

        public virtual bool TryPrognosis(Hediff hediff, out Prognosis p) => Prognosis.TryMake(hediff, out p);

        public virtual Texture2D? CapacityIcon(string defName) => null;

        public virtual Texture? SkillIcon(SkillDef skill) => null;

        public virtual Color SkillColor(int level) => Color.white;

        public virtual Texture? PassionIcon(Passion passion) => passion == Passion.Major ? SkillUI.PassionMajorIcon : passion == Passion.Minor ? SkillUI.PassionMinorIcon : null;

        // False when the draw failed and the window should fall back
        public virtual bool Run(string part, Action draw)
        {
            try
            {
                draw();
            }
            finally
            {
                HoldTips = false;
                Reset();
            }
            for (int i = 0; i < later.Count; i++) later[i]();
            later.Clear();
            return true;
        }

        public virtual bool Failed(string part) => false;

        public virtual void Later(Action action) => later.Add(action);

        public virtual void Reset()
        {
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            Text.WordWrap = true;
            GUI.color = Color.white;
        }

        public virtual void WindowBackground(Rect rect) => Widgets.DrawWindowBackground(rect);

        // Returns the room left on the title bar
        public virtual Rect TitleBar(Rect bar, Texture2D? icon, string name, float age, Action close)
        {
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.MiddleLeft;
            float width = Text.CalcSize(name).x;
            Widgets.Label(new Rect(bar.x + 4f, bar.y, width + 4f, bar.height), name);
            Reset();
            Rect closeRect = new Rect(bar.xMax - 22f, bar.y + (bar.height - 18f) / 2f, 18f, 18f);
            if (Widgets.ButtonImage(closeRect, TexButton.CloseXSmall)) Later(close);
            float x = bar.x + width + 12f;
            return new Rect(x, bar.y, closeRect.x - 8f - x, bar.height);
        }

        public virtual float SortButtonWidth(string label) => Text.CalcSize(label).x + 40f;

        public virtual void SortButton(Rect rect, Rect screen, string label, bool descending, string tip, SortList list)
        {
            if (Widgets.ButtonText(new Rect(rect.x, rect.y, rect.width - 26f, rect.height), label))
            {
                List<FloatMenuOption> options = new List<FloatMenuOption>();
                for (int i = 0; i < list.sorts.Count; i++)
                {
                    SummaryColumn column = list.sorts[i].column;
                    options.Add(new FloatMenuOption(column.label, () => list.pick(column)));
                }
                Find.WindowStack.Add(new FloatMenu(options, list.title));
            }
            Rect direction = new Rect(rect.xMax - 24f, rect.y + (rect.height - 24f) / 2f, 24f, 24f);
            if (Widgets.ButtonImage(direction, descending ? SortingDescendingTex : SortingTex)) list.setDescending(!descending);
            Tip(rect, label, tip);
        }

        public virtual void StopSearchOnClickAway()
        {
        }

        // True when the text changed; a click outside or Escape lets go of the keyboard, as the game's search boxes do
        public virtual bool Search(Rect rect, ref string text, string control, string hint, string found)
        {
            Event e = Event.current;
            if (GUI.GetNameOfFocusedControl() == control)
            {
                if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
                {
                    UI.UnfocusCurrentControl();
                    e.Use();
                }
                else if (e.type == EventType.MouseDown && !rect.Contains(e.mousePosition))
                {
                    UI.UnfocusCurrentControl();
                }
            }
            GUI.SetNextControlName(control);
            string next = Widgets.TextField(rect, text);
            bool focused = GUI.GetNameOfFocusedControl() == control;
            if (next.Length == 0 && !focused) Line(rect.ContractedBy(6f, 0f), hint, TextFaint, TextAnchor.MiddleLeft);
            if (next == text) return false;
            text = next;
            return true;
        }

        public virtual void SummaryStrip(Rect room, List<Stat> stats)
        {
            float x = room.x;
            Text.Anchor = TextAnchor.MiddleLeft;
            for (int i = 0; i < stats.Count; i++)
            {
                Stat stat = stats[i];
                float width = Text.CalcSize(stat.text).x;
                if (x + width > room.xMax) break;
                Rect rect = new Rect(x, room.y, width, room.height);
                GUI.color = stat.count > 0 ? stat.color : TextDim;
                Widgets.Label(rect, stat.text);
                Tip(rect, stat.title, stat.tip);
                x += width + 16f;
            }
            Reset();
        }

        public virtual bool Button(Rect rect, string label, Texture2D? icon, Color accent, bool enabled = true, string? tip = null, string? tipTitle = null, bool on = false)
        {
            bool clicked = Widgets.ButtonText(rect, label, true, true, enabled);
            if (on) Widgets.DrawHighlightSelected(rect);
            if (tip != null) Tip(rect, tipTitle ?? label, tip);
            return clicked && enabled;
        }

        public virtual float ButtonWidth(string label) => Text.CalcSize(label).x + 24f;

        // Returns the inner rect; titleBar is the heading's row
        public virtual Rect Panel(Rect rect, string title, Texture2D? icon, out Rect titleBar, float tools)
        {
            Widgets.DrawMenuSection(rect);
            titleBar = new Rect(rect.x + 8f, rect.y, rect.width - 16f, HeadHeight);
            Line(titleBar, title, TextBright, TextAnchor.MiddleLeft);
            Widgets.DrawLineHorizontal(rect.x + 4f, titleBar.yMax, rect.width - 8f);
            return new Rect(rect.x + 4f, titleBar.yMax + 4f, rect.width - 8f, rect.yMax - titleBar.yMax - 8f);
        }

        public virtual void Line(Rect rect, string text, Color color, TextAnchor anchor)
        {
            GUI.color = color;
            Text.Anchor = anchor;
            Text.WordWrap = false;
            Widgets.Label(rect, text.Truncate(rect.width, truncated));
            Text.WordWrap = true;
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        public virtual float Width(string text) => Text.CalcSize(text).x;

        // The least width a column needs for its heading
        public virtual float HeadingWidth(string label) => Text.CalcSize(label).x + 24f;

        public virtual void Tip(Rect rect, string title, string? body, Color? accent = null)
        {
            if (HoldTips || !Mouse.IsOver(rect)) return;
            TooltipHandler.TipRegion(rect, new TipSignal(body.NullOrEmpty() ? title : body, TipId(rect)));
        }

        // Keyed by the region, not the text, so a tip whose text changes while shown stays open
        protected static int TipId(Rect rect)
        {
            unchecked
            {
                int hash = (int)rect.x;
                hash = hash * 397 ^ (int)rect.y;
                hash = hash * 397 ^ (int)rect.width;
                return hash * 397 ^ (int)rect.height;
            }
        }

        public virtual void SkillTip(Rect rect, int id, SkillRecord record)
        {
            if (HoldTips || !Mouse.IsOver(rect)) return;
            int level = record.GetLevel();
            if (!skillTips.TryGetValue(id, out var tip) || tip.level != level || tip.passion != record.passion)
            {
                tip = (level, record.passion, record.def.LabelCap + ": " + level + " (" + record.LevelDescriptor + ")\n\n" + record.def.description);
                skillTips[id] = tip;
            }
            TooltipHandler.TipRegion(rect, tip.text);
        }

        public virtual float Hover(Rect rect, int salt, bool over) => over ? 1f : 0f;

        public virtual void Fill(Rect rect, Color color) => Widgets.DrawBoxSolid(rect, color);

        // Rounded in the UI Rethemed look; corners are Corners flags
        public virtual void Face(Rect rect, Color color, int corners = 15) => Widgets.DrawBoxSolid(rect, color);

        public virtual void Border(Rect rect, Color color)
        {
            GUI.color = color;
            Widgets.DrawBox(rect);
            GUI.color = Color.white;
        }

        public virtual void BeginBatch() { }

        public virtual void EndBatch() { }

        public virtual void Bar(Rect bar, float level, Color color)
        {
            Widgets.DrawBoxSolid(bar, BGDark);
            Widgets.DrawBoxSolid(new Rect(bar.x, bar.y, Mathf.Max(2f, bar.width * Mathf.Clamp01(level)), bar.height), color);
        }

        public virtual void Gauge(Rect bar, float level, Color color) => Bar(bar, level, color);

        public virtual void BleedingHeart(Rect rect, float bloodLeft, float bleedRate)
        {
            GUI.DrawTexture(rect, BleedingTex, ScaleMode.ScaleToFit);
        }

        public virtual void SortMarker(Rect rect, bool descending)
        {
            GUI.DrawTexture(rect, descending ? SortingDescendingTex : SortingTex, ScaleMode.ScaleToFit);
        }

        public virtual void CenteredIcon(Rect box, Texture? icon, float size)
        {
            if (icon == null) return;
            GUI.DrawTexture(new Rect(box.center.x - size / 2f, box.center.y - size / 2f, size, size), icon, ScaleMode.ScaleToFit);
        }

        public virtual void DrawIcon(Rect rect, Texture? icon, Color color)
        {
            if (icon == null) return;
            GUI.color = color;
            GUI.DrawTexture(rect, icon, ScaleMode.ScaleToFit);
            GUI.color = Color.white;
        }

        // True when clicked
        public virtual bool SortHeading(Rect cell, string label, Texture? icon, bool sorted, bool descending, string tip, bool left)
        {
            bool over = Mouse.IsOver(cell);
            if (over) Widgets.DrawHighlight(cell);
            float marker = sorted ? 14f : 0f;
            Rect text = new Rect(cell.x + 2f, cell.y, cell.width - 4f - marker, cell.height);
            Line(text, label, sorted || over ? Color.white : TextDim, left ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter);
            if (sorted) SortMarker(new Rect(cell.xMax - marker, cell.y + (cell.height - 12f) / 2f, 12f, 12f), descending);
            Tip(cell, label, tip);
            return Widgets.ButtonInvisible(cell);
        }

        public virtual void Empty(Rect rect, string text)
        {
            GUI.color = TextDim;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(rect.ContractedBy(12f), text);
            Reset();
        }

        public virtual void Portrait(Rect slot, Pawn pawn, Color color)
        {
            GUI.DrawTexture(slot, PortraitsCache.Get(pawn, slot.size, Rot4.South));
        }

        public virtual void Slot(Rect slot, Color color, Thing thing)
        {
            Widgets.DrawBoxSolid(slot, BGDark);
            GUI.color = Fade(color, 0.5f);
            Widgets.DrawBox(slot);
            GUI.color = Color.white;
            Widgets.ThingIcon(slot.ContractedBy(3f), thing);
        }

        // True when clicked
        public virtual bool AddButton(Rect rect, string title, string tip)
        {
            Rect icon = new Rect(rect.center.x - 8f, rect.center.y - 8f, 16f, 16f);
            if (Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);
            GUI.DrawTexture(icon, TexButton.Plus);
            Tip(rect, title, tip);
            return Widgets.ButtonInvisible(rect);
        }

        // Null when the box wasn't clicked
        public virtual bool? Tick(Rect box, object group, bool value, bool enabled, string tipTitle, string tip)
        {
            bool now = value;
            Widgets.Checkbox(box.x, box.y, ref now, box.width, !enabled);
            Tip(box, tipTitle, tip);
            return now == value ? null : (bool?)now;
        }

        public virtual void DrawSettings(Rect rect) => SettingsPage.Draw(rect);
    }
}
