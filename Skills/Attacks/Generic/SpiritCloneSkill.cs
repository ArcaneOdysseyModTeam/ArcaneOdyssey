using ArcaneOdyssey.Buffs.Minions;
using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Projectiles.Relics.Minions;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	public class SpiritCloneSkill : AttackSkill
	{
		public override int Damage => 30;

		public override int Shoot => ModContent.ProjectileType<SpiritMinion>();

		public override int Scroll => 0;

		public override int UseStyleID => ItemUseStyleID.Swing;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			player.AddBuff(ModContent.BuffType<SpiritMinionBuff>(), 2);
			return true;
		}

		public override void AttackStats(Player player, Imbuable imbue, ref Vector2 position, ref Vector2 velocity, ref int damage, ref float knockback)
		{
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is CrystalOrb;
		}
	}
}
