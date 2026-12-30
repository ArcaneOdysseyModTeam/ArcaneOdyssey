using ArcaneOdyssey.NPCs.Town;

namespace ArcaneOdyssey.Guidebook.Pages
{
	[LegacyName("ForgingBronze")]
	public class AboutOdysseySystem : GuidebookPage
	{
		public override ushort PageNum => After<SpecialDashes>();

		public override bool MetConditions(Player player) => AOUtils.NPCAlive<ShipMaster>();
	}
}
