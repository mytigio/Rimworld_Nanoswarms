using RimWorld;
using Verse;

namespace Nanoswarms
{
    public class CompAbilityEffect_Control : CompAbilityEffect
    {
        public new CompProperties_AbilityControl Props => (CompProperties_AbilityControl)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);
            if (!parent.pawn.IsNanoswarmAndroid()) return;
            var targetPawn = target.Pawn;
            NanoswarmsHelper.WriteLog($"Attempt to add Control Array to {targetPawn?.Name} brain.");
            if (targetPawn != null && parent.pawn.Faction != null)
            {
                NanoswarmsHelper.WriteLog($"Set control array faction to {parent.pawn.Faction.Name}.");

                if (!targetPawn.HostileTo(parent.pawn) && targetPawn.Faction != null)
                {
                    targetPawn.Faction.TryAffectGoodwillWith(parent.pawn.Faction, -20);
                }

                if (targetPawn.IsAnimal || !ModsConfig.IdeologyActive)
                {
                    targetPawn.SetFaction(parent.pawn.Faction);
                }
                else
                {
                    targetPawn.SetFaction(null);
                    if (targetPawn.guest == null)
                    {
                        targetPawn.guest = new Pawn_GuestTracker(targetPawn);
                    }
                    targetPawn.guest.SetGuestStatus(parent.pawn.Faction, GuestStatus.Slave);
                }
                
                if (targetPawn.abilities == null)
                {
                    targetPawn.abilities = new Pawn_AbilityTracker(targetPawn);
                }
                NanoswarmsHelper.WriteLog($"Create control array hediff.");
                var controlArray = HediffMaker.MakeHediff(Props.hediffDef, targetPawn,
                    targetPawn.health.hediffSet.GetBrain());
                NanoswarmsHelper.WriteLog($"Add hediff {controlArray.Label} to {targetPawn.health.hediffSet.GetBrain()}.");
                targetPawn.health.AddHediff(controlArray,targetPawn.health.hediffSet.GetBrain(),null,null);
            }
        } 
    }
}