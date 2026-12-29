using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Projectiles.Relics;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	[LegacyName("FlogSkill")]
	public class FloganymaiSkill : AttackSkill
	{
		public override int Damage => 120;

		public override int Shoot => ModContent.ProjectileType<Floganymai>();

		public override int Scroll => 0;

		public override int UseStyleID => ItemUseStyleID.Shoot;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}

		public override void AttackStats(Player player, Imbuable imbue, ref Vector2 position, ref Vector2 velocity, ref int damage, ref float knockback)
		{
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool PreActivate(Player player, Imbuable imbue) => player.ownedProjectileCounts[Shoot] < 1;

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is EmberStaff;
		}
	}
}
