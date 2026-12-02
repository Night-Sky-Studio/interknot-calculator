using InterknotCalculator.Core.Classes.Modifiers;
using InterknotCalculator.Core.Enums;

namespace InterknotCalculator.Core.Classes.DriveDiscSets;

public class BloodwingNocturne : DriveDiscSet {
    public BloodwingNocturne() : base(DriveDiscSetId.BloodwingNocturne) {
        PartialBonus = [new(Affix.EnergyRegenRatio, 0.2)];
        
        // The equipper's CRIT DMG increases by 30%, and Daze dealt by attacks increases by 5%.
        FullBonus = [
            new(Affix.CritDamage, 0.3),
            new(Affix.DazeBonus, 0.05)
        ];
    }
    
    private bool IsActive { get; set; }

    void Activate(Context c) {
        if (IsActive) return;
        IsActive = true;
        
        // ...increases all squad members' Sharp DMG dealt by 8% for 25s
        foreach (var a in c.Team.Values) {
            a.GetStat(Affix.SharpDmgBonus)
                .Add(ModifierKey.DiscSet(Id, true), 0.08, ModifierType.CombatFlat);
        }
    }

    public override void RegisterHooks(Context ctx, uint equipper = 0) {
        base.RegisterHooks(ctx, equipper);

        ctx.Events.OnActionExecuted += (c, e) => {
            var agent = c.Team[equipper];
            
            // If the equipper is a Stun character, using an EX Special Attack or Chain Attack
            // while their CRIT Rate is greater than or equal to 50%...
            if (agent != e.Agent ||
                agent.Speciality is not Speciality.Stun ||
                e.Ability.Tag is not (SkillTag.ExSpecial or SkillTag.Chain) ||
                agent.CritRate < 0.5) return;
            
            Activate(c);
        };
    }
}