using Content.Shared._CD.Snowball.Components;
using Content.Shared.Stunnable;
using Content.Shared.Throwing;
using JetBrains.Annotations;

namespace Content.Shared._CD.Snowball;

[UsedImplicitly]
public abstract class SharedSnowballSystem : EntitySystem
{
    [Dependency] private SharedStunSystem _stunSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SnowballComponent, ThrowDoHitEvent>(OnSnowballHit);
        SubscribeLocalEvent<SnowballComponent, LandEvent>(OnSnowballLand);
    }

    private void OnSnowballLand(Entity<SnowballComponent> entity, ref LandEvent args)
    {
        SmackSnowball(entity);
    }

    private void OnSnowballHit(Entity<SnowballComponent> entity, ref ThrowDoHitEvent args)
    {
        SmackSnowball(entity, args.Target);
    }

    protected virtual void SmackSnowball(Entity<SnowballComponent> entity, EntityUid? target = null) { }
}

