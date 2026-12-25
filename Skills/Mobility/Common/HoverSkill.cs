using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Mobility.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Mobility.Common
{
	public class HoverSkill : ModSkill
	{
		public override SkillType SkillSlot => SkillType.Mobility;

		public override void Activate(Player player, Imbuable Imbue)
		{
			player.carpet = true;
			player.GetModPlayer<HoverPlayer>().hasHoverEquipped = true;
			if (player.carpetTime > 0 && player.controlJump)
			{
				player.moveSpeed += Imbue.ScrollSpeed.MultiToPercent();
				Imbuable.RequestMobilityCircle(Imbue.Item, player, Projectiles.MobilityCircleMode.Hover, false);
			}
			else
				player.carpetTime = (player.carpetTime * Imbue.ScrollDamage).Round();
		}

		public override int Scroll => ModContent.ItemType<HoverScroll>();
	}
}
