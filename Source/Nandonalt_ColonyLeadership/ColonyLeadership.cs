using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Nandonalt_ColonyLeadership;

[StaticConstructorOnStartup]
public static class ColonyLeadership
{
    public static readonly string helpNotes = "GovTypeFaq".Translate();

    private static readonly Texture2D DeadColonistTex = ContentFinder<Texture2D>.Get("UI/Misc/DeadColonist");

    public static readonly Texture2D Icon_MentalStateNonAggro =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MentalStateNonAggro");

    public static readonly Texture2D Icon_MentalStateAggro =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MentalStateAggro");

    public static readonly Texture2D Icon_MedicalRest =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MedicalRest");

    public static readonly Texture2D Icon_Sleeping = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Sleeping");

    public static readonly Texture2D Icon_Fleeing = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Fleeing");

    public static readonly Texture2D Icon_Attacking = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Attacking");

    public static readonly Texture2D Icon_Idle = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Idle");

    public static readonly Texture2D Icon_Burning = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Burning");

    public static readonly Texture2D Icon_Star = ContentFinder<Texture2D>.Get("ColonyLeadership/star");

    public static readonly Texture2D Icon_Inspired = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Inspired");

    private static string lastReadVersion = "none";
    public static readonly string newVersion = "v1.5";
    public static readonly List<GovType> govtypes = [];
    public static GovType tempGov = null;
    public static GameInfo gameInfoTemp = null;
    public static readonly bool useLogging = false;


    static ColonyLeadership()
    {
        new Harmony("com.nandonalt.colonyleadership").PatchAll(Assembly.GetExecutingAssembly());

        govtypes.Add(new GovType("Democracy", "DemocracyDesc", "Leader"));
        govtypes.Add(new GovType("Dictatorship", "DictatorshipDesc", "Dictator"));
        if (!File.Exists(Path.Combine(GenFilePaths.SaveDataFolderPath, "ColonyLeadershipGlobal.xml")))
        {
            return;
        }

        try
        {
            Scribe.loader.InitLoading(Path.Combine(GenFilePaths.SaveDataFolderPath, "ColonyLeadershipGlobal.xml"));
            Scribe_Values.Look(ref lastReadVersion, "lastReadVersion", "none");
            Scribe.loader.FinalizeLoading();
        }
        catch (Exception ex)
        {
            Log.Error($"Exception loading colony leadership userdata: {ex}");
            Scribe.ForceStop();
        }
    }


    public static void Save()
    {
        try
        {
            var path = Path.Combine(GenFilePaths.SaveDataFolderPath, "ColonyLeadershipGlobal.xml");
            var label = "ColonyLeadershipGlobal";

            void Action()
            {
                Scribe_Values.Look(ref lastReadVersion, "lastReadVersion", "none");
            }

            SafeSaver.Save(path, label, Action);
        }
        catch (Exception ex)
        {
            Log.Error($"Exception while saving colony leadership userdata: {ex}");
        }
    }
}