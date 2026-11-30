using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Nandonalt_ColonyLeadership;

public class PlaceWorker_BallotBox : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        var allBuildingsColonist = map.listerThings.AllThings;
        var ballotBox = allBuildingsColonist.FirstOrDefault(b => b.def.defName is "BallotBox" or "BallotBox_Blueprint");
        if (ballotBox != null)
        {
            return new AcceptanceReport("OnlyOnePerColony".Translate(ballotBox.def.LabelCap));
        }

        return true;
    }

    public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
    {
        var ourMap = Find.CurrentMap;
        GenDraw.DrawFieldEdges(WatchBuildingUtility.CalculateWatchCells(def, center, rot, ourMap).ToList());
    }
}