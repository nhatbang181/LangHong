namespace LangHong.Combat.Domain
{
    public readonly struct CombatInput
    {
        public CombatInput(short moveHorizontal, short moveVertical, CombatButtons buttons)
        {
            MoveHorizontal = moveHorizontal;
            MoveVertical = moveVertical;
            Buttons = buttons;
        }

        public short MoveHorizontal { get; }

        public short MoveVertical { get; }

        public CombatButtons Buttons { get; }
    }
}
