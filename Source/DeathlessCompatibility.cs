using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Zellno.XenomorphDeathlessCompatibility
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        private const string HarmonyId =
            "zellno.xenomorphdeathlesscompatibility";

        static Bootstrap()
        {
            try
            {
                Type embryoType = AccessTools.TypeByName(
                    "AvP.HediffComp_XenoEmbryo");

                if (embryoType == null)
                {
                    Log.Error("[ZXDC] Alien embryo type not found.");
                    return;
                }

                MethodInfo target = AccessTools.DeclaredMethod(
                    embryoType, "Burst", Type.EmptyTypes);

                if (target == null)
                {
                    Log.Error("[ZXDC] Burst method not found.");
                    return;
                }

                Harmony harmony = new Harmony(HarmonyId);

                harmony.Patch(
                    target,
                    transpiler: new HarmonyMethod(
                        typeof(BurstPatch),
                        nameof(BurstPatch.Transpiler)));

                Log.Message("[ZXDC] Patch initialization completed.");
            }
            catch (Exception exception)
            {
                Log.Error("[ZXDC] Initialization failed: " + exception);
            }
        }
    }

    public static class BurstPatch
    {
        public static IEnumerable<CodeInstruction> Transpiler(
            IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> code = instructions.ToList();

            MethodInfo originalKill = AccessTools.Method(
                typeof(Thing),
                nameof(Thing.Kill),
                new Type[]
                {
                    typeof(DamageInfo?),
                    typeof(Hediff)
                });

            MethodInfo replacement = AccessTools.Method(
                typeof(BurstPatch),
                nameof(KillRespectingDeathless));

            if (originalKill == null || replacement == null)
            {
                Log.Error("[ZXDC] Required methods not found. Patch skipped.");
                return code;
            }

            List<int> matches = new List<int>();

            for (int i = 0; i < code.Count; i++)
            {
                if (code[i].opcode == OpCodes.Callvirt &&
                    Equals(code[i].operand, originalKill))
                {
                    matches.Add(i);
                }
            }

            if (matches.Count != 2)
            {
                Log.Error(
                    "[ZXDC] Unexpected Kill call count: " +
                    matches.Count + ". Patch skipped.");

                return code;
            }

            int onMapKill = matches[1];

            code[onMapKill].opcode = OpCodes.Call;
            code[onMapKill].operand = replacement;

            Log.Message(
                "[ZXDC] On-map chestburst Kill call replaced.");

            return code;
        }

        public static void KillRespectingDeathless(
            Thing target,
            DamageInfo? damage,
            Hediff culprit)
        {
            Pawn pawn = target as Pawn;

            if (pawn != null &&
                !pawn.Dead &&
                culprit != null &&
                culprit.def.defName == "AvP_PostBurstWound" &&
                SanguophageUtility
                    .ShouldBeDeathrestingOrInComaInsteadOfDead(pawn))
            {
                Log.Message(
                    "[ZXDC] Vanilla Deathless protection preserved: " +
                    pawn.LabelShort);

                return;
            }

            target.Kill(damage, culprit);
        }
    }
}
