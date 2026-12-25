using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Accessories.Helpers;
using ArcaneOdyssey.Items.Scrolls.Mobility.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Mobility.Rare
{
	[LegacyName("BasicFlight")]
	public class FlightSkill : ModSkill
	{
		public override SkillType SkillSlot => SkillType.Mobility;

		public override int Scroll => ModContent.ItemType<FlightScroll>();

		public override void Activate(Player player, Imbuable imbue)
		{
			var item = new Item(ModContent.ItemType<FlightCore>());
			item.active = false;
			player.ApplyEquipFunctional(item, false);
		}
	}
}
