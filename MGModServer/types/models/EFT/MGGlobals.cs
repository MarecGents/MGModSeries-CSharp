using SPTarkov.Server.Core.Models.Spt.Tables.Globals;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace _MGMod.types.models.EFT;
public interface ICustomItemBuffs
{
    public Dictionary<string, List<StimulatorBuff>>? Buffs { get; set; }
}

public class CustomGlobals: ICustomItemBuffs
{
    public Dictionary<string, Preset>?  ItemPresets { get; set; }
    public Dictionary<string, List<StimulatorBuff>>? Buffs { get; set; }
}
