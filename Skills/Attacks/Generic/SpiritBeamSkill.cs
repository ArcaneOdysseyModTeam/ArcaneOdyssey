using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Projectiles.Relics;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;


namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	public class SpiritBeamSkill : AttackSkill
	{
		public override int Damage => 30;

		public override int Shoot => ModContent.ProjectileType<Nichtetheis>();

		public override int Scroll => 0;

		public override float Speed => 7f;

		public override int UseStyleID => ItemUseStyleID.Shoot;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is StaffofNight;
		}
	}
}
