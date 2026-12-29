using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Skills.Base;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	public class ThakrousiSkill : DashSkill
	{
		public override int Damage => 20;

		public override float Knockback => 6.25f;

		public override int Scroll => 0;

		public override void Activate(Player player, Imbuable imbue)
		{
			player.ArcaneOdyssey()?.SetDash(new Thakrousi(imbue));
		}

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is TidestoneBand;
		}
	}
}
