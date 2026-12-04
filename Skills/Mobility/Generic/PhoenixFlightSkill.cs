using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Accessories.Helpers;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Mobility.Generic
{
	[LegacyName("PhoenixFlight")]
	public class PhoenixFlightSkill : ModSkill
	{
		public override SkillType SkillSlot => SkillType.Mobility;

		public override int Scroll => 0;

		public override void Activate(Player player, Imbuable imbue)
		{
#pragma warning disable IDE0017 // Simplify object initialization
			var item = new Item(ModContent.ItemType<PhoenixWings>());
			item.active = false;
#pragma warning restore IDE0017 // Simplify object initialization
			player.ApplyEquipFunctional(item, false);
		}
	}
}
