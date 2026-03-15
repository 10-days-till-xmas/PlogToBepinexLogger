using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Logger = plog.Logger;

namespace PlogToBepinexLogger.Patchers;
[HarmonyPatch]
public static class PloggerPatcher
{
    [HarmonyTargetMethods]
    public static IEnumerable<MethodBase> FindConstructors() => typeof(Logger).GetConstructors();

    [HarmonyPostfix]
    public static void AddBepinexHandler(Logger __instance)
    {
        __instance.AddHandler(new BepinexHandler(Plugin.Logger));
    }
}