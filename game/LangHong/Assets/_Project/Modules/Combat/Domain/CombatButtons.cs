using System;

namespace LangHong.Combat.Domain
{
    [Flags]
    public enum CombatButtons : ushort
    {
        None = 0,
        BasicAttack = 1 << 0,
        SkillOne = 1 << 1,
        SkillTwo = 1 << 2,
        Guard = 1 << 3,
        Dodge = 1 << 4,
        Jump = 1 << 5
    }
}
