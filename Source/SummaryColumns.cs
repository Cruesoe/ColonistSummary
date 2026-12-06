using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistSummary
{
    // Session lifetime, from defs and translations only
    [StaticConstructorOnStartup]
    public static class SummaryColumns
    {
        public const string SkillsKey = "Skills";
        public const string CapacitiesKey = "Capacities";

        public static readonly UsualOrderColumn Usual = new UsualOrderColumn();
        public static readonly NameColumn Name = new NameColumn();
        public static readonly List<SummaryColumn> SummaryPage = new List<SummaryColumn>();
        public static readonly List<SummaryColumn> HealthPage = new List<SummaryColumn>();
        public static readonly List<PawnCapacityDef> Capacities = new List<PawnCapacityDef>();
        // Hideable entries for the settings page in table order: a single column, or a whole block of skills or capacities
        public static readonly List<SummaryColumn> SummaryChoices = new List<SummaryColumn>();
        public static readonly List<SummaryColumn> HealthChoices = new List<SummaryColumn>();

        public const string TitleIcon = "clipboard-text";
        public const string HealthIcon = "heartbeat";
        public const string ColonistsIcon = "users";
        public const string BleedingIcon = "drop";
        public const string TemperatureIcon = "thermometer";
        public const string UsualIcon = "list-numbers";
        public const string NameIcon = "identification-card";
        public const string SkillIcon = "graduation-cap";
        public const string CapacityIcon = "heart";
        public const string WeaponIcon = "sword";
        public const string ApparelIcon = "t-shirt";
        public const string ArmorIcon = "shield";
        public const string AgeIcon = "hourglass";
        public const string DownedIcon = "person-arms-spread";
        public const string TendingIcon = "first-aid";
        public const string OperationsIcon = "syringe";
        public const string MedicineIcon = "first-aid-kit";
        public const string MentalIcon = "smiley-meh";

        static SummaryColumns()
        {
            Usual.label = "ColonistSummary_Sort_Usual".Translate();
            Usual.tip = "ColonistSummary_Sort_UsualTip".Translate();
            Usual.iconName = UsualIcon;
            Name.label = "ColonistSummary_Name".Translate();
            Name.tip = "ColonistSummary_SortNameTip".Translate();
            Name.iconName = NameIcon;

            List<SummaryColumn> page = SummaryPage;
            List<SummaryColumn> choices = SummaryChoices;
            Add(page, choices, new IdeoColumn(), "Ideo", "hands-praying");
            Add(page, choices, new XenotypeColumn(), "Xenotype", "dna");
            Add(page, choices, new AgeColumn(), "Age", AgeIcon);
            Add(page, choices, new HostilityColumn(), "Hostility", "crosshair");
            Add(page, choices, new JobColumn(), "Job", "briefcase");
            Add(page, choices, new MoodColumn(), "Mood", "smiley");
            Add(page, choices, new NeedColumn(row => row.food), "Food", "fork-knife");
            Add(page, choices, new NeedColumn(row => row.rest), "Rest", "bed");
            Add(page, choices, new NeedColumn(row => row.joy), "Recreation", "game-controller");
            choices.Add(Block(SkillsKey, SkillIcon));
            foreach (SkillDef skill in DefDatabase<SkillDef>.AllDefs.OrderByDescending(s => s.listOrder))
            {
                page.Add(new SkillColumn(skill) { iconName = SkillIcon, key = "Skill_" + skill.defName, hideKey = SkillsKey });
            }
            Add(page, choices, new GearColumn(true), "Weapon", WeaponIcon);
            Add(page, choices, new GearColumn(false), "Apparel", ApparelIcon);
            Add(page, choices, new ArmorColumn(0), "Sharp", ArmorIcon);
            Add(page, choices, new ArmorColumn(1), "Blunt", ArmorIcon);
            Add(page, choices, new ArmorColumn(2), "Heat", ArmorIcon);
            Add(page, choices, new ComfortColumn(), "Comfort", TemperatureIcon);
            Add(page, choices, new MoveSpeedColumn(), "MoveSpeed", "person-simple-run");

            page = HealthPage;
            choices = HealthChoices;
            Add(page, choices, new HealthPercentColumn(), "Health", HealthIcon);
            Add(page, choices, new PainColumn(), "Pain", "lightning");
            choices.Add(Block(CapacitiesKey, CapacityIcon));
            Capacities.AddRange(DefDatabase<PawnCapacityDef>.AllDefs.Where(c => c.showOnHumanlikes || c.showOnAnimals).OrderBy(c => c.listOrder));
            for (int i = 0; i < Capacities.Count; i++)
            {
                page.Add(new CapacityColumn(Capacities[i], i) { iconName = CapacityIcon, key = "Capacity_" + Capacities[i].defName, hideKey = CapacitiesKey });
            }
            Add(page, choices, new BleedingColumn(), "Bleeding", BleedingIcon);
            Add(page, choices, new InfectionColumn(), "Infection", "virus");
            Add(page, choices, new HediffCellColumn(h => h.tending, 130f), "Tending", TendingIcon);
            Add(page, choices, new MedicalCareColumn(), "MedicalCare", MedicineIcon);
            Add(page, choices, new SelfTendColumn(), "SelfTend", "hand-heart");
            Add(page, choices, new HediffCellColumn(h => h.missing, 130f), "Missing", "bone");
            Add(page, choices, new ImplantsColumn(), "Implants", "gear-six");
            Add(page, choices, new HediffCellColumn(h => h.chronic, 160f), "Chronic", "pill");
            Add(page, choices, new HediffCellColumn(h => h.conditions, 160f), "Conditions", "warning");
            Add(page, choices, new OperationsColumn(), "Operations", OperationsIcon);
        }

        public static List<SummaryColumn> For(SummaryPage page) => page == ColonistSummary.SummaryPage.Health ? HealthPage : SummaryPage;

        private static void Add(List<SummaryColumn> page, List<SummaryColumn> choices, SummaryColumn column, string key, string icon)
        {
            column.key = key;
            column.hideKey = key;
            column.label = ("ColonistSummary_Column_" + key).Translate();
            column.tip = ("ColonistSummary_Column_" + key + "Tip").Translate();
            column.iconName = icon;
            page.Add(column);
            choices.Add(column);
        }

        private static SummaryColumn Block(string key, string icon) => new UsualOrderColumn
        {
            key = key,
            hideKey = key,
            label = ("ColonistSummary_Column_" + key).Translate(),
            tip = ("ColonistSummary_Column_" + key + "Tip").Translate(),
            iconName = icon
        };
    }
}
