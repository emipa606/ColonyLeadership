using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Nandonalt_ColonyLeadership;

[HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawIcons")]
public static class ColonistBarColonistDrawer_DrawIcons
{
    private static ColonistBar ColonistBar => Find.ColonistBar;

    public static bool Prefix(Rect rect, Pawn colonist)
    {
        if (colonist.Dead)
        {
            return true;
        }

        var num = 20f * ColonistBar.Scale;
        var vector = new Vector2(rect.x + 1f, rect.yMax - num - 1f);
        var hasTarget = false;
        if (colonist.CurJob != null)
        {
            var def = colonist.CurJob.def;
            if (def == JobDefOf.AttackMelee || def == JobDefOf.AttackStatic || def == JobDefOf.Wait_Combat &&
                colonist.stances.curStance is Stance_Busy { focusTarg.IsValid: true })
            {
                hasTarget = true;
            }
        }

        Hediff Leader = TeachingUtility.leaderH(colonist);
        if (colonist.InAggroMentalState)
        {
            DrawIcon(ColonyLeadership.Icon_MentalStateAggro, ref vector, colonist.MentalStateDef.LabelCap);
        }
        else if (colonist.InMentalState)
        {
            DrawIcon(ColonyLeadership.Icon_MentalStateNonAggro, ref vector, colonist.MentalStateDef.LabelCap);
        }
        else if (colonist.InBed() && colonist.CurrentBed().Medical)
        {
            DrawIcon(ColonyLeadership.Icon_MedicalRest, ref vector, "ActivityIconMedicalRest");
        }
        else if (colonist.CurJob != null && colonist.jobs.curDriver.asleep)
        {
            DrawIcon(ColonyLeadership.Icon_Sleeping, ref vector, "ActivityIconSleeping");
        }
        else if (colonist.CurJob != null && colonist.CurJob.def == JobDefOf.FleeAndCower)
        {
            DrawIcon(ColonyLeadership.Icon_Fleeing, ref vector, "ActivityIconFleeing");
        }
        else if (hasTarget)
        {
            DrawIcon(ColonyLeadership.Icon_Attacking, ref vector, "ActivityIconAttacking");
        }
        else if (colonist.mindState.IsIdle && GenDate.DaysPassed >= 1)
        {
            DrawIcon(ColonyLeadership.Icon_Idle, ref vector, "ActivityIconIdle");
        }
        else if (Leader != null)
        {
            DrawIcon(ColonyLeadership.Icon_Star, ref vector, Leader.LabelBase);
        }

        if (colonist.IsBurning())
        {
            DrawIcon(ColonyLeadership.Icon_Burning, ref vector, "ActivityIconBurning");
        }

        else if (colonist.Inspired)
        {
            DrawIcon(ColonyLeadership.Icon_Inspired, ref vector, colonist.InspirationDef.LabelCap);
        }

        return false;
    }

    private static void DrawIcon(Texture2D icon, ref Vector2 pos, string tooltip)
    {
        var num = 20f * ColonistBar.Scale;
        var rect = new Rect(pos.x, pos.y, num, num);
        GUI.DrawTexture(rect, icon);
        TooltipHandler.TipRegion(rect, tooltip);
        pos.x += num;
    }
}