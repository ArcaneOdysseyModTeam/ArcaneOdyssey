using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Dashes.Rare;
using ArcaneOdyssey.Skills.Base;
using System;


namespace ArcaneOdyssey.Skills.Dashes.Rare
{
	public class WalkSkill : DashSkill
	{
		public override int Scroll => ModContent.ItemType<WalkRite>();

		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Walk1(imbue), 3 * Math.Sign(player.velocity.X));
		}
	}
}
