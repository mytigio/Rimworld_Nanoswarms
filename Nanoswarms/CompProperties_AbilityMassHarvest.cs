using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Nanoswarms
{
    public class CompProperties_AbilityMassHarvest : CompProperties_AbilityEffect
    {
        public CompProperties_AbilityMassHarvest()
        {
            compClass = typeof(CompAbilityEffect_MassHarvest);
        }
    }
}