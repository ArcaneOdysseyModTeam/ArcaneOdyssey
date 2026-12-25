using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Dashes.Common;
using ArcaneOdyssey.Skills.Base;


namespace ArcaneOdyssey.Skills.Dashes.Common
{
	public class CrashSkill : DashSkill
	{
		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Crash(imbue));
		}

		public override int Damage => 50;

		public override int Scroll => ModContent.ItemType<CrashScroll>();
	}
}
