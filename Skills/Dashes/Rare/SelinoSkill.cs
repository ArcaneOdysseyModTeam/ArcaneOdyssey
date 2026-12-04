using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Dashes.Rare;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Dashes.Rare
{
	public class SelinoSkill : DashSkill
	{
		public override int Damage => 50;
		public override int Scroll => ModContent.ItemType<SelinoTechnique>();
		public override float Knockback => 8f;

		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Selino1(imbue));
		}
	}
}
