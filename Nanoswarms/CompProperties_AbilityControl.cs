using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Nanoswarms
{
    public class CompProperties_AbilityControl : CompProperties_AbilityEffect
    {
        public HediffDef hediffDef;
        
        public CompProperties_AbilityControl()
        {
            compClass = typeof(CompAbilityEffect_Control);
        }
    }
}