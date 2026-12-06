namespace ColonistSummary
{
    public class MoveSpeedColumn : TextColumn
    {
        public MoveSpeedColumn()
        {
            width = 76f;
        }

        protected override string CellText(PawnSummary row) => row.moveSpeedText;

        protected override float Value(PawnSummary row) => row.moveSpeed;

        protected override string CellTip(PawnSummary row) => row.moveSpeedTip;
    }
}
