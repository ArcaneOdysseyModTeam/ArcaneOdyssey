using ArcaneOdyssey.Imbues.Base;
using ArcaneOdyssey.Items.Scrolls.Attacks.Rare;
using ArcaneOdyssey.Projectiles.Berserker;
using ArcaneOdyssey.Skills.Base;
using Terraria.DataStructures;

namespace ArcaneOdyssey.Skills.Attacks.Rare
{
	public class ShotSkill : AttackSkill
	{
		public override int Damage => 50;

		public override int Shoot => ModContent.ProjectileType<ShotTechnique>();

		public override int Scroll => ModContent.ItemType<ShotScroll>();

		public override float Speed => 5f;

		public override bool Attack(Player player, Imbuable imbue, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int damage, float knockback)
		{
			ActivateAbility(player, imbue);
			return true;
		}
	}
}
