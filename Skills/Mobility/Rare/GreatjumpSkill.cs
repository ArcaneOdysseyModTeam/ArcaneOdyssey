using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Mobility.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Mobility.Rare
{
	public class GreatjumpSkill : DashSkill
	{
		public override int Scroll => ModContent.ItemType<GreatjumpTechnique>();

		public override int Damage => 40;

		public override void Activate(Player player, Imbuable imbue)
		{
			var dash = new Greatjump(imbue);
			player.ArcaneOdyssey().OmniDash = dash;
			player.ArcaneOdyssey().OmniDashDir = -2;
		}
	}
}
