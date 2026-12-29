using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.FightingStyles.Normal;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	public class CannonFistSkill : StrikeSkill
	{
		public override int Shoot => ProjectileID.CannonballFriendly;

		public override float Knockback => 2f;

		public override float Speed => 8f;

		public override int UseStyleID => ItemUseStyleID.Swing;

		public override void AttackStats(Player player, Imbuable imbue, ref Vector2 position, ref Vector2 velocity, ref int damage, ref float knockback)
		{
			if (player.ConsumeItem(ItemID.Cannonball))
			{
				velocity *= 2;
				damage *= 2;
				knockback *= 2;
			}
		}

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is CannonFist;
		}
	}
}
