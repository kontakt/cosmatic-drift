using Content.Shared.Nutrition.EntitySystems;
using Robust.Shared.Audio;

namespace Content.Shared._CD.Snowball.Components;

[Access(typeof(SharedSnowballSystem))]
[RegisterComponent]
public sealed partial class SnowballComponent : Component
{
    [DataField("sound")]
    public SoundSpecifier Sound { get; private set; } = new SoundCollectionSpecifier("desecration");  //new SoundPathSpecifier("/Audio/Effects/hit_kick.ogg");

    public float HitHeatAdjustment { get; private set; } = -10000f;

}

