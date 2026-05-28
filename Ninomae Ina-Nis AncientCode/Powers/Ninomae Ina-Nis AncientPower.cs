using BaseLib.Abstracts;
using BaseLib.Extensions;
using Ninomae_Ina_Nis_Ancient.Ninomae_Ina_Nis_AncientCode.Extensions;
using Godot;

namespace Ninomae_Ina_Nis_Ancient.Ninomae_Ina_Nis_AncientCode.Powers;

public abstract class Ninomae_Ina_Nis_AncientPower : CustomPowerModel
{
    //Loads from Ninomae_Ina_Nis_Ancient/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}