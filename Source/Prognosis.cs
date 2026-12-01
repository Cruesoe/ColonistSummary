using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    // How a disease's race against immunity is going
    public struct Prognosis
    {
        private const float CloseShare = 0.85f;

        public bool immunizable;
        public bool fullyImmune;
        public bool needsTending;
        public bool fatalUntended;
        public float immunity;
        public float severity;
        public float scale;
        public float daysToImmune;
        public float daysToDeath;
        public Outcome outcome;

        public float Fraction(float value) => scale > 0f ? Mathf.Clamp01(value / scale) : 0f;

        // From the game's own immunity and severity rates; false for anything without visible immunity
        public static bool TryMake(Hediff hediff, out Prognosis p)
        {
            p = default;
            Pawn? pawn = hediff.pawn;
            if (pawn == null || pawn.Dead || !(hediff is HediffWithComps withComps) || withComps.comps == null) return false;
            HediffComp_Immunizable? immunity = null;
            HediffComp_TendDuration? tend = null;
            float perDay = 0f;
            float tendedPart = 0f;
            try
            {
                for (int i = 0; i < withComps.comps.Count; i++)
                {
                    HediffComp comp = withComps.comps[i];
                    if (comp is HediffComp_Immunizable found && !found.Props.hidden) immunity = found;
                    if (comp is HediffComp_TendDuration tendDuration) tend = tendDuration;
                    if (comp is HediffComp_SeverityModifierBase modifier)
                    {
                        float change = modifier.SeverityChangePerDay();
                        perDay += change;
                        if (comp is HediffComp_TendDuration) tendedPart += change;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
            if (immunity == null) return false;
            bool lethal = hediff.def.lethalSeverity > 0f;
            p.immunizable = true;
            p.severity = hediff.Severity;
            p.scale = lethal ? hediff.def.lethalSeverity : hediff.def.maxSeverity < float.MaxValue ? hediff.def.maxSeverity : 1f;
            p.immunity = immunity.Immunity;
            p.fullyImmune = immunity.FullyImmune;
            p.daysToImmune = float.PositiveInfinity;
            p.daysToDeath = float.PositiveInfinity;
            bool tended = tend != null && tend.IsTended;
            p.needsTending = !tended && hediff.TendableNow();
            ImmunityRecord? record = pawn.health.immunity.GetImmunityRecord(hediff.def);
            if (record != null && !p.fullyImmune)
            {
                float immunityPerDay = record.ImmunityChangePerTick(pawn, true, hediff) * GenDate.TicksPerDay;
                if (immunityPerDay > 0f) p.daysToImmune = (1f - record.immunity) / immunityPerDay;
            }
            if (lethal && perDay > 0f) p.daysToDeath = Mathf.Max(0f, p.scale - p.severity) / perDay;
            p.outcome = Judge(p, p.daysToDeath, perDay);
            float untendedPerDay = perDay - tendedPart;
            if (tended && lethal && untendedPerDay > perDay && untendedPerDay > 0f && p.outcome != Outcome.Fatal)
            {
                p.fatalUntended = Judge(p, Mathf.Max(0f, p.scale - p.severity) / untendedPerDay, untendedPerDay) == Outcome.Fatal;
            }
            return true;
        }

        private static Outcome Judge(Prognosis p, float daysToDeath, float perDay)
        {
            if (p.fullyImmune) return perDay < 0f ? Outcome.Recovering : Outcome.Stable;
            if (float.IsInfinity(daysToDeath)) return Outcome.Survive;
            if (p.daysToImmune >= daysToDeath) return Outcome.Fatal;
            float peak = p.severity + perDay * p.daysToImmune;
            return peak >= p.scale * CloseShare ? Outcome.Close : Outcome.Survive;
        }
    }
}
