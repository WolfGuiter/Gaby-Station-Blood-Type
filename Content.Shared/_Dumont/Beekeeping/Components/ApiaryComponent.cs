using Robust.Shared.GameStates;
using Robust.Shared.Serialization;
using Content.Shared.Chemistry.Components;

namespace Content.Shared._Dumont.Beekeeping.Components;

[RegisterComponent, NetworkedComponent,]
public sealed partial class ApiaryComponent : Component
{
    [DataField]
    public int Apiary_max_frames = 3;

    [DataField]
    public float Bee_ratio = 0.5f;

    [DataField]
    public float Bee_prob_new_bee = 0.2f;

    [DataField]
    public int Bee_resource_honeycomb_cost = 100;

    [DataField]
    public int Bee_resource_new_bee_cost = 50;

    [DataField]
    public int Bee_resources = 0;

    [DataField]
    public List<EntityUid> Owned_bees = new();

    [ViewVariables]
    public EntityUid? Queen_bee = null;
    [ViewVariables]
    public Entity<SolutionComponent>? Honeycombs_solution = null;

    [ViewVariables]
    public Entity<SolutionComponent>? HiveFrame_solution = null;
}