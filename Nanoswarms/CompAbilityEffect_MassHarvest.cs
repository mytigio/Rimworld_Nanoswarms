using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Nanoswarms
{
    public class CompAbilityEffect_MassHarvest : CompAbilityEffect
    {
        public new CompProperties_AbilityMassHarvest Props => (CompProperties_AbilityMassHarvest)props;

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            var valid = base.Valid(target, throwMessages);
            NanoswarmsHelper.WriteLog($"Determine if mass harvest is a valid cast: {valid}");
            return valid;
        }
        
        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            NanoswarmsHelper.WriteLog($"Applying MassHarvest on {target.Label} at {target.Cell}");
            foreach (IntVec3 item in GenRadial.RadialCellsAround(target.Cell, parent.def.EffectRadius, useCenter: true))
            {
                if (!item.InBounds(parent.pawn.Map))
                {
                    continue;
                }
                var thingList = item.GetThingList(parent.pawn.Map);
                for (int num = thingList.Count - 1; num >= 0; num--)
                {
                    Thing thing = thingList[num];
                    if (thing is Plant plant)
                    {
                        var harvestedThingDef = plant.def.plant.harvestedThingDef;
                        if (harvestedThingDef != null)
                        {
                            //harvest the plant.
                            var yieldBonus = 2.0f;
                            var yield = GenMath.RoundRandom((plant.YieldNow() * yieldBonus));
                            if (yield > 0)
                            {
                                var harvestedThing = ThingMaker.MakeThing(harvestedThingDef);
                                harvestedThing.stackCount = yield;
                                if (parent.pawn.Faction != Faction.OfPlayer)
                                {
                                    harvestedThing.SetForbidden(true);
                                }

                                Find.QuestManager.Notify_PlantHarvested(parent.pawn, harvestedThing);
                                GenPlace.TryPlaceThing(harvestedThing, item, parent.pawn.Map, ThingPlaceMode.Near);
                                parent.pawn.records.Increment(RecordDefOf.PlantsHarvested);
                            }

                            if (plant.HarvestableNow)
                            {
                                foreach (ThingComp allComp in plant.AllComps)
                                {
                                    foreach (var extraHarvest in allComp.GetAdditionalHarvestYield())
                                    {
                                        Thing extraHarvestThing = ThingMaker.MakeThing(extraHarvest.thingDef);
                                        extraHarvestThing.stackCount = extraHarvest.count;
                                        GenPlace.TryPlaceThing(extraHarvestThing, item, parent.pawn.Map, ThingPlaceMode.Near);
                                    }
                                }
                            }
                        }
                        else
                        {
                            //kill the plant.
                            thing.Kill();
                        }
                        plant.PlantCollected(parent.pawn, PlantDestructionMode.Cut);
                    }
                }
            }
        }
    }
}