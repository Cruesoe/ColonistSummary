using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    // The vanilla settings page; the UI Rethemed add-on draws its own
    [StaticConstructorOnStartup]
    public static class SettingsPage
    {
        private const float Gap = 24f;
        private const float RowHeight = 24f;
        private static readonly Listing_Standard left = new Listing_Standard();
        private static readonly Listing_Standard right = new Listing_Standard();

        // Session lifetime, from translations only
        private static readonly string windowTitle = "ColonistSummary_Settings_Window".Translate();
        private static readonly string fitWidth = "ColonistSummary_Settings_FitWidth".Translate();
        private static readonly string fitWidthTip = "ColonistSummary_Settings_FitWidthTip".Translate();
        private static readonly string fitHeight = "ColonistSummary_Settings_FitHeight".Translate();
        private static readonly string fitHeightTip = "ColonistSummary_Settings_FitHeightTip".Translate();
        private static readonly string widthTip = "ColonistSummary_Settings_WidthTip".Translate();
        private static readonly string heightTip = "ColonistSummary_Settings_HeightTip".Translate();
        private static readonly string fitLabel = "ColonistSummary_Settings_FitToColonists".Translate();
        private static readonly string fitTip = "ColonistSummary_Settings_FitToColonistsTip".Translate();
        private static readonly string resetLabel = "ColonistSummary_Settings_Reset".Translate();
        private static readonly string summaryTitle = "ColonistSummary_Settings_SummaryPage".Translate();
        private static readonly string healthTitle = "ColonistSummary_Settings_HealthPage".Translate();
        private static readonly string prisonersLabel = "ColonistSummary_Settings_Prisoners".Translate();
        private static readonly string prisonersTip = "ColonistSummary_Settings_PrisonersTip".Translate();
        private static readonly string animalsLabel = "ColonistSummary_Settings_Animals".Translate();
        private static readonly string animalsTip = "ColonistSummary_Settings_AnimalsTip".Translate();
        private static readonly string columnsResetLabel = "ColonistSummary_Settings_ColumnsReset".Translate();
        // Tips for columns whose DLC is missing, built on first draw
        private static readonly Dictionary<SummaryColumn, string> needsTips = new Dictionary<SummaryColumn, string>();

        private static Vector2 rightScroll;
        private static float rightHeight;
        // Rebuilt only when the value it shows changes
        private static string widthLabel = "";
        private static float widthShown = -1f;
        private static string heightLabel = "";
        private static float heightShown = -1f;

        private static ColonistSummarySettings Settings => ColonistSummaryMod.Settings;

        public static void Draw(Rect rect)
        {
            ColonistSummarySettings settings = Settings;
            WindowSize size = settings.size;
            Relabel(size);
            float half = Mathf.Floor((rect.width - Gap) / 2f);

            left.Begin(new Rect(rect.x, rect.y, half, rect.height));
            Heading(left, windowTitle);
            left.CheckboxLabeled(fitWidth, ref size.fitWidth, fitWidthTip);
            if (!size.fitWidth) size.widthScale = Mathf.Round(left.SliderLabeled(widthLabel, size.widthScale, size.widthRange.min, size.widthRange.max, 0.6f, widthTip) * 100f) / 100f;
            left.CheckboxLabeled(fitHeight, ref size.fitHeight, fitHeightTip);
            if (!size.fitHeight) size.heightScale = Mathf.Round(left.SliderLabeled(heightLabel, size.heightScale, size.heightRange.min, size.heightRange.max, 0.6f, heightTip) * 100f) / 100f;
            left.CheckboxLabeled(fitLabel, ref settings.fitToColonists, fitTip);
            if ((!size.IsDefault || !settings.fitToColonists) && left.ButtonText(resetLabel, null, 0.3f)) settings.ResetWindow();
            left.End();

            Rect outRect = new Rect(rect.xMax - half, rect.y, half, rect.height);
            Rect view = new Rect(0f, 0f, outRect.width - 16f, Mathf.Max(rightHeight, outRect.height));
            Widgets.BeginScrollView(outRect, ref rightScroll, view);
            right.Begin(view);
            Heading(right, summaryTitle);
            Ticks(right, SummaryColumns.SummaryChoices);
            right.Gap();
            Heading(right, healthTitle);
            bool prisoners = settings.healthPrisoners;
            bool animals = settings.healthAnimals;
            right.CheckboxLabeled(prisonersLabel, ref settings.healthPrisoners, prisonersTip);
            right.CheckboxLabeled(animalsLabel, ref settings.healthAnimals, animalsTip);
            if (prisoners != settings.healthPrisoners || animals != settings.healthAnimals) SummaryData.SetDirty();
            Ticks(right, SummaryColumns.HealthChoices);
            if ((settings.AnyHidden || !settings.healthPrisoners || settings.healthAnimals) && right.ButtonText(columnsResetLabel, null, 0.4f)) settings.ResetColumns();
            rightHeight = right.CurHeight;
            right.End();
            Widgets.EndScrollView();
        }

        private static void Heading(Listing_Standard listing, string title)
        {
            Text.Font = GameFont.Medium;
            listing.Label(title);
            Text.Font = GameFont.Small;
            listing.GapLine();
        }

        // Columns whose DLC is missing are greyed out, with the requirement in the tip
        private static void Ticks(Listing_Standard listing, List<SummaryColumn> choices)
        {
            ColonistSummarySettings settings = Settings;
            for (int i = 0; i < choices.Count; i++)
            {
                SummaryColumn column = choices[i];
                string? needs = column.Requirement;
                bool on = !settings.IsHidden(column.hideKey);
                bool was = on;
                Rect row = listing.GetRect(RowHeight);
                Widgets.CheckboxLabeled(row, column.label, ref on, needs != null);
                if (Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                    TooltipHandler.TipRegion(row, needs == null ? column.tip : NeedsTip(column, needs));
                }
                if (on != was) settings.SetHidden(column.hideKey, !on);
            }
        }

        private static string NeedsTip(SummaryColumn column, string dlc)
        {
            if (!needsTips.TryGetValue(column, out string? tip))
            {
                tip = column.tip + "\n\n" + "ColonistSummary_Settings_NeedsDlc".Translate(dlc);
                needsTips[column] = tip;
            }
            return tip;
        }

        private static void Relabel(WindowSize size)
        {
            if (size.widthScale != widthShown)
            {
                widthShown = size.widthScale;
                widthLabel = "ColonistSummary_Settings_Width".Translate(widthShown.ToStringPercent());
            }
            if (size.heightScale != heightShown)
            {
                heightShown = size.heightScale;
                heightLabel = "ColonistSummary_Settings_Height".Translate(heightShown.ToStringPercent());
            }
        }
    }
}
