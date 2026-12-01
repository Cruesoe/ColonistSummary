using System;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class ColonistSummaryMod : Mod
    {
        public static ColonistSummaryMod? Instance { get; private set; }
        public static ColonistSummarySettings Settings { get; private set; } = null!;

        public ColonistSummaryMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<ColonistSummarySettings>();
        }

        public override string SettingsCategory() => Content.Name;

        public override void DoSettingsWindowContents(Rect inRect)
        {
            try
            {
                Skin.Current.DrawSettings(inRect);
            }
            catch (Exception ex) when (Skin.Themed)
            {
                Skin.FallBack(ex);
            }
            Skin.Current.Reset();
        }
    }
}
