using System.Collections.Generic;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons.Behaviors;

namespace AbilityChoice.AbilityChoices.Hero.Rosalia;

public class FlightBoost : HeroAbilityChoice
{
    public override string HeroId => TowerType.Rosalia;

    public override Dictionary<int, string> Descriptions1 => new()
    {
        {7, "Upgraded Jetpack! Rosalia moves faster and pursues Bloons over the whole map while in Jetpack mode!"},
        {18, "Upgraded Weapons! Rosalia always attacks using both weapons! Scatter Missile fires more missiles, and Kinetic Charge does heaps more damage."}
    };

    public override Dictionary<int, string> Descriptions2 => new()
    {
        {7, "Upgraded Weapons! Rosalia always attacks using both weapons!"},
        {18, "Upgraded Jetpack! Rosalia moves faster and pursues Bloons over the whole map while in Jetpack mode! Scatter Missile fires more missiles, and Kinetic Charge does heaps more damage."}
    };

    public override void Apply1(TowerModel model)
    {
        UpgradedJetpack(model);
        if (model.tier >= 18)
        {
            BothWeapons(model);
        }
    }

    public override void Apply2(TowerModel model)
    {
        BothWeapons(model);
        if (model.tier >= 18)
        {
            UpgradedJetpack(model);
        }
    }

    private static void UpgradedJetpack(TowerModel model)
    {
        model.GetDescendant<FlightBoostAbilityModel>().Mutator.Mutate(model, model);
    }

    private static void BothWeapons(TowerModel model)
    {
        model.GetDescendant<SwapProjectileModel>().emitBoth = true;
    }
}
