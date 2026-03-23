using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace WorldMapMaster.src.Map;

public class CustomWaypointMapLayer(ICoreAPI api, IWorldMapManager mapSink) : WaypointMapLayer(api, mapSink)
{
    public override void OnMouseMoveClient(MouseEvent args, GuiElementMap mapElem, StringBuilder hoverText)
    {
        WorldMapMasterReforgedModSystem.TrackedWaypointIndex = -1;

        base.OnMouseMoveClient(args, mapElem, hoverText);
    }
}
