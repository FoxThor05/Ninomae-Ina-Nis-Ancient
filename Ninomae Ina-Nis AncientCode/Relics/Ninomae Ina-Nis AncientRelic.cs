using BaseLib.Abstracts;
using BaseLib.Extensions;
using Ninomae_Ina_Nis_Ancient.Ninomae_Ina_Nis_AncientCode.Extensions;
using Godot;

namespace Ninomae_Ina_Nis_Ancient.Ninomae_Ina_Nis_AncientCode.Relics;

public abstract class Ninomae_Ina_Nis_AncientRelic : CustomRelicModel
{
    //Ninomae_Ina_Nis_Ancient/images/relics
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}