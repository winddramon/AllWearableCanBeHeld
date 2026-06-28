using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace AllWearableCanBeHeld
{
    [BepInPlugin("Yoshiko_G.AllWearableCanBeHeld", "AllWearableCanBeHeld", "1.0.0")]
    public class AllWearableCanBeHeldMain : BaseUnityPlugin
    {
        private void Awake()
        {
            Harmony harmony = new Harmony("Yoshiko_G.AllWearableCanBeHeld");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(Item), "SetupItems")]
    [HarmonyPriority(Priority.VeryLow)]
    class Item_SetupItems_Patch
    {
        static void Postfix()
        {
            foreach(var iInfo in Item.GlobalItems)
            {
                if (iInfo.Value.wearable)
                {
                    iInfo.Value.wearableCanBeHeld = true;
                }
            }
            //Debug.Log("Already patched.");
        }
    }
}