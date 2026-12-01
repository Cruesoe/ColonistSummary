using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class SkillColumn : BlockColumn
    {
        public override Texture? HeadingIcon => Skin.Current.SkillIcon(skill);

        private const float BoxSize = 26f;
        private const float PassionSize = 12f;
        private const float MaxLevel = 20f;

        public readonly SkillDef skill;

        public SkillColumn(SkillDef skill)
        {
            this.skill = skill;
            label = skill.skillLabel.CapitalizeFirst();
            tip = skill.description;
            width = 38f;
        }

        public override void Cell(Rect rect, PawnSummary row)
        {
            SkillRecord? record = row.pawn.skills?.GetSkill(skill);
            if (record == null) return;
            Rect box = new Rect(Mathf.Round(rect.center.x - BoxSize / 2f), Mathf.Round(rect.center.y - BoxSize / 2f), BoxSize, BoxSize);
            float hover = Skin.Current.Hover(box, 30412, Mouse.IsOver(box));
            if (record.TotallyDisabled)
            {
                Skin.Current.Face(box, Skin.Fade(Skin.Current.BGDark, 0.6f));
                Skin.Current.Line(box, "-", Skin.Current.TextFaint, TextAnchor.MiddleCenter);
            }
            else
            {
                int level = record.GetLevel();
                Color color = Skin.Current.SkillColor(level);
                Skin.Current.Face(box, Color.Lerp(Skin.Current.BG, color, 0.15f + 0.35f * Mathf.Clamp01(level / MaxLevel)));
                Skin.Current.Border(box, Color.Lerp(Skin.Fade(color, 0.6f), Color.white, 0.5f * hover));
                Skin.Current.Line(box, level.ToStringCached(), Skin.Current.TextBright, TextAnchor.MiddleCenter);
                if (record.passion != Passion.None)
                {
                    Texture? passion = Skin.Current.PassionIcon(record.passion);
                    if (passion != null) Skin.Current.DrawIcon(new Rect(box.xMax - PassionSize + 3f, box.y - 4f, PassionSize, PassionSize), passion, Color.white);
                }
            }
            if (Mouse.IsOver(box)) Skin.Current.SkillTip(box, row.pawn.thingIDNumber * 397 + skill.index, record);
        }

        // Disabled skills sort lowest; equal levels sort by passion
        public override int Compare(PawnSummary a, PawnSummary b)
        {
            SkillRecord? x = Record(a);
            SkillRecord? y = Record(b);
            if (x == null || y == null) return (x != null).CompareTo(y != null);
            int byLevel = x.GetLevel().CompareTo(y.GetLevel());
            return byLevel != 0 ? byLevel : ((int)x.passion).CompareTo((int)y.passion);
        }

        private SkillRecord? Record(PawnSummary row)
        {
            SkillRecord? record = row.pawn.skills?.GetSkill(skill);
            return record == null || record.TotallyDisabled ? null : record;
        }
    }
}
