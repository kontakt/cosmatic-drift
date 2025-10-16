using Content.Server.Fluids.EntitySystems;
using Content.Server.Nutrition.Components;
using Content.Server.Popups;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.IdentityManagement;
using Content.Shared.Nutrition;
using Content.Shared.Nutrition.Components;
using Content.Shared.Nutrition.EntitySystems;
using Content.Shared.Rejuvenate;
using Content.Shared.Throwing;
using Content.Shared.Trigger.Components;
using Content.Shared.Trigger.Systems;
using Content.Shared.Chemistry.EntitySystems;
using JetBrains.Annotations;
using Robust.Shared.Audio;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Player;
using Content.Shared._CD.Snowball.Components;
using Content.Shared._CD.Snowball;
using Content.Shared.Chemistry.Components;
using Content.Shared.FixedPoint;
using Content.Shared.EntityEffects.EffectConditions;
using Content.Server.Temperature.Systems;

namespace Content.Server._CD.Snowball;

[UsedImplicitly]
public sealed class SnowballSystem : SharedSnowballSystem
{
    [Dependency] private readonly PuddleSystem _puddle = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly TemperatureSystem _temperatureSystem = default!;

    public override void Initialize()
    {
        base.Initialize();
    }

    protected override void SmackSnowball(Entity<SnowballComponent> entity, EntityUid? target = null)
    {
        // The entity is deleted, so play the sound at its position rather than parenting
        var coordinates = Transform(entity).Coordinates;
        _audio.PlayPvs(_audio.ResolveSound(entity.Comp.Sound), coordinates, AudioParams.Default.WithVariation(0.125f).WithPitchScale(2f));

        // Spill a small puddle to make the floor slick
        var solution = new Solution("Water", FixedPoint2.New(2));
        _puddle.TrySpillAt(entity.Owner, solution, out _, false);

        // Heat loss
        if (target is not null)
            _temperatureSystem.ChangeHeat((EntityUid)target, entity.Comp.HitHeatAdjustment);

        QueueDel(entity);
    }
}
