using Robust.Shared.Prototypes;

namespace Content.Shared._Dumont.Beekeeping.Prototypes;

[Prototype]
public sealed partial class ApiaryPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set;} = default!;

    [DataField(required: true)]
    public LocId Name;
}