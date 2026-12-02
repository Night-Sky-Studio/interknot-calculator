using InterknotCalculator.Core.Classes.Agents;
using InterknotCalculator.Core.Classes.Modifiers;
using InterknotCalculator.Core.Enums;

namespace InterknotCalculator.Core.Classes.DriveDiscSets;

public class MonumentOfTheStar : DriveDiscSet {
    public MonumentOfTheStar() : base(DriveDiscSetId.MonumentOfTheStar) {
        PartialBonus = [new(Affix.DefRatio, 0.16)];
        FullBonus = [new(Affix.CritRate, 0.12)];
    }

    public override void RegisterHooks(Context ctx, uint equipper = 0) {
        base.RegisterHooks(ctx, equipper);

        ctx.Events.OnCalculationStarted += c => {
            var agent = c.Team[equipper];
            if (agent is ArmorerAgent a) {
                a.DefPen.Add(ModifierKey.DiscSet(Id, true), 0.2, ModifierType.CombatFlat);
            }
        };
    }
}