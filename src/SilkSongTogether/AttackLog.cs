using System;
using BepInEx.Logging;
using GlobalEnums;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace SilkSongTogether;

// Attack runs once per swing, before the hitbox finds zero or more targets.
[HarmonyPatch(typeof(HeroController), "Attack", typeof(AttackDirection))]
internal static class AttackLog
{
    internal static ManualLogSource? Source { get; set; }

    [HarmonyPostfix]
    private static void AfterAttack(HeroController __instance, AttackDirection __0,
        DamageEnemies ___currentSlashDamager, NailSlash ____slashComponent, Downspike ___currentDownspike,
        float ___wandererDashComboWindowTimer, float ___silkTauntEffectTimeLeft)
    {
        var log = Source;
        if (log == null) return;

        try
        {
            var player = __instance.playerData;
            string crest = player.CurrentCrestID;
            string move = __0.ToString();
            DamageEnemies? damage = ___currentSlashDamager;

            // FSM attacks do not replace currentSlashDamager. Never reuse the previous swing.
            if (___wandererDashComboWindowTimer > 0 && crest == "Wanderer")
            {
                move = "DashCombo";
                damage = null;
            }
            else if (__0 == AttackDirection.downward &&
                     __instance.Config.DownSlashType != HeroControllerConfig.DownSlashTypes.Slash)
            {
                if (__instance.Config.DownSlashType == HeroControllerConfig.DownSlashTypes.DownSpike)
                {
                    move = ___currentDownspike ? ___currentDownspike.name : "DownSpike";
                    damage = ___currentDownspike ? ___currentDownspike.EnemyDamager : null;
                }
                else
                {
                    move = __instance.Config.DownSlashEvent;
                    damage = null;
                }
            }
            else if (____slashComponent)
            {
                move = string.IsNullOrEmpty(____slashComponent.animName)
                    ? ____slashComponent.name : ____slashComponent.animName;
            }

            string value = damage
                ? $"EstDamage={Estimate(__instance, damage!, ___silkTauntEffectTimeLeft > 0)}"
                : $"BaseDamage={player.nailDamage}";
            log.LogInfo($"[{log.SourceName}] Attack | Crest={crest} | {__0}/{move} | {value}");
        }
        catch (Exception error)
        {
            // Diagnostics must not interrupt combat if a game update changes the attack data.
            log.LogWarning($"Attack ({__0}) | Damage unavailable: {error.Message}");
        }
    }

    private static int Estimate(HeroController hero, DamageEnemies hit, bool tauntActive)
    {
        // Use a separate stack. DoDamage would consume taunt, roll crits and change hit counts.
        var stack = new DamageStack();
        stack.SetupNew(hit.useNailDamage
            ? Mathf.RoundToInt(hero.playerData.nailDamage * hit.nailDamageMultiplier)
            : hit.damageDealt);
        if (hit.useNailDamage || hit.useHeroDamageAffectors)
        {
            if (hit.NailImbuement)
                stack.AddMultiplier(hit.NailImbuement.NailDamageMultiplier);
            if (hero.WarriorState.IsInRageMode && DamageEnemies.IsNailAttackObject(hit.gameObject))
                stack.AddMultiplier(Gameplay.WarriorDamageMultiplier);

            var combo = hero.HunterUpgState;
            if (combo.CurrentMeterHits > 0)
            {
                if (Gameplay.HunterCrest2.IsEquipped && combo.CurrentMeterHits >= Gameplay.HunterComboHits)
                    stack.AddMultiplier(Gameplay.HunterComboDamageMult);
                else if (Gameplay.HunterCrest3.IsEquipped)
                {
                    if (combo.IsComboMeterAboveExtra)
                        stack.AddMultiplier(Gameplay.HunterCombo2ExtraDamageMult);
                    else if (combo.CurrentMeterHits >= Gameplay.HunterCombo2Hits)
                        stack.AddMultiplier(Gameplay.HunterCombo2DamageMult);
                }
            }
            if (tauntActive)
                stack.AddMultiplier(1.5f);
            if (Gameplay.BarbedWireTool && Gameplay.BarbedWireTool.Status.IsEquipped)
                stack.AddMultiplier(Gameplay.BarbedWireDamageDealtMultiplier);
            stack.AddOffset(-hit.damageDealtOffset);
        }
        stack.AddMultiplier(hit.DamageMultiplier);
        return stack.PopDamage();
    }
}
