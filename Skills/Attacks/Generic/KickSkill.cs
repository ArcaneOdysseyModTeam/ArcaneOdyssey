using ArcaneOdyssey.Imbues;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.FightingStyles.Normal;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	[LegacyName("ILegKick")]
	public class KickSkill : StrikeSkill
	{
		public override int UseStyleID => ItemUseStyleID.HiddenAnimation;

		public override void AttackStats(Player player, Imbuable imbue, ref Vector2 position, ref Vector2 velocity, ref int damage, ref float knockback)
		{
			base.AttackStats(player, imbue, ref position, ref velocity, ref damage, ref knockback);
			position.Y += Player.defaultHeight / 2f;
		}

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is FightingStyle style && ImbueID.Sets.LegStyle[style.ID];
		}
	}
}
