using System.Collections.Generic;
using Verse;

namespace Nanoswarms
{
    public class HediffGiver_RandomWithSeverityNoLetter : HediffGiver
    {
        public float mtbDays;
        public float Severity = 1.0f;
        public bool sendLetter = false;

        public override void OnIntervalPassed(Pawn pawn, Hediff cause)
        {
            float chance = ChanceFactor(pawn);
            var hediffs = new List<Hediff>();
            if (chance != 0f && Rand.MTBEventOccurs(mtbDays / chance, 60000f, 60f) && TryApply(pawn, hediffs))
            {
                if (hediffs.Count > 0)
                {
                    hediffs.ForEach(x => x.Severity = Severity);
                    if (sendLetter)
                    {
                        SendLetter(pawn, cause);
                    }
                }
            }
        }
    }
}