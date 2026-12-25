using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Dashes.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Dashes.Common
{
	public class ReflexSkill : DashSkill
	{
		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Reflex(imbue.Item));
		}

		public override int Scroll => ModContent.ItemType<ReflexScroll>();
	}
}
