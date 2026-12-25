using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Dashes.Common;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Dashes.Common
{
	public class BreathtakerSkill : DashSkill
	{
		public override int Scroll => ModContent.ItemType<BreathtakerTechnique>();
		public override int Damage => 20;

		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Breathtaker(imbue));
		}
	}
}
