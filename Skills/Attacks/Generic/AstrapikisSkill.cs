using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Imbues.Relics;
using ArcaneOdyssey.Projectiles.Relics;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Generic
{
	public class AstrapikisSkill : AttackSkill
	{
		public override int Damage => 20;

		public override int Shoot => ModContent.ProjectileType<Astrapikis>();

		public override int Scroll => 0;

		public override float Knockback => 3.75f;

		public override float Speed => .9f;

		public override int UseStyleID => ItemUseStyleID.Swing;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}

		public override bool PreActivate(Player player, Imbuable imbue) => player.ownedProjectileCounts[Shoot] < 1;

		public override bool CanBeAppliedTo(ISkillCompatible imbue)
		{
			return imbue is EaglePatrimony;
		}
	}
}
