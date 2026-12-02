global using BTD_Mod_Helper.Extensions;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.ModOptions;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MelonLoader;
using UnityEngine;
using BloonsClicker;

[assembly: MelonInfo(typeof(BloonsClickerMod), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace BloonsClicker;

public class BloonsClickerMod : BloonsTD6Mod
{
    public static readonly ModSettingDouble ClickRadius = new(6.0)
    {
        displayName = "Click radius (world units)",
        min = 1,
        max = 40,
        slider = true
    };

    public static readonly ModSettingBool HoldToPop = new(true)
    {
        displayName = "Hold mouse to keep popping"
    };

    public static readonly ModSettingInt PopDamage = new(1)
    {
        displayName = "Damage per click",
        min = 1,
        max = 10000
    };

    public override void OnUpdate()
    {
        var game = InGame.instance;
        if (game == null || game.bridge == null) return;

        bool clicked = HoldToPop ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);
        if (!clicked) return;

        var cam = game.sceneCamera;
        if (cam == null) return;
        var world = cam.ScreenToWorldPoint(Input.mousePosition);

        float r2 = (float)(ClickRadius * ClickRadius);

        foreach (var b in game.bridge.GetAllBloons())
        {
            if (b == null) continue;

            var pos = b.GetPosition();
            float dx = pos.x - world.x;
            float dy = pos.y - world.y;
            if (dx * dx + dy * dy > r2) continue;

            b.GetSimBloon().Degrade(PopDamage, null, null, null);
        }
    }
}