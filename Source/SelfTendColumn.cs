using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    public class SelfTendColumn : SummaryColumn
    {
        private const float TickSize = 22f;

        public SelfTendColumn()
        {
            width = 84f;
        }

        private static bool Shows(Pawn pawn) => pawn.IsColonist && !pawn.Dead && !pawn.DevelopmentalStage.Baby() && pawn.playerSettings != null;

        public override void Cell(Rect rect, PawnSummary row)
        {
            Pawn pawn = row.pawn;
            if (!Shows(pawn)) return;
            bool able = !pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor);
            Rect tick = new Rect(Mathf.Round(rect.center.x - TickSize / 2f), Mathf.Round(rect.center.y - TickSize / 2f), TickSize, TickSize);
            bool? clicked = Skin.Current.Tick(tick, this, pawn.playerSettings.selfTend, able, label, row.Health.selfTendTip);
            if (clicked == null || clicked.Value == pawn.playerSettings.selfTend) return;
            pawn.playerSettings.selfTend = clicked.Value;
            if (clicked.Value && pawn.workSettings != null && pawn.workSettings.GetPriority(WorkTypeDefOf.Doctor) == 0)
            {
                Messages.Message("MessageSelfTendUnsatisfied".Translate(pawn.LabelShort, pawn), MessageTypeDefOf.CautionInput, false);
            }
        }

        public override int Compare(PawnSummary a, PawnSummary b) => Value(a).CompareTo(Value(b));

        private static int Value(PawnSummary row) => !Shows(row.pawn) ? -1 : row.pawn.playerSettings.selfTend ? 1 : 0;
    }
}
